using System.Net;
using System.Net.Http.Json;
using System.Text;
using Fridgely.Api.Inventory;
using Fridgely.Api.Products;

namespace Fridgely.Api.Tests;

public class InventoryTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static readonly DateOnly Soon = new DateOnly(2030, 1, 2);

    [Theory]
    [InlineData("GET", "/inventory")]
    [InlineData("PUT", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("PATCH", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("DELETE", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("GET", "/products/4000000000013")]
    public async Task SignedOutCaller_IsRejected(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path)
        {
            Content = JsonContent.Create(new { barcode = FakeOpenFoodFacts.Milk, expiresOn = Soon }),
        };

        var response = await api.CreateClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserWithoutFamily_HasNoInventory()
    {
        var (client, _) = await api.SignUpAsync();

        var list = await client.GetAsync("/inventory");
        var add = await AddAsync(client, Guid.NewGuid());

        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, add.StatusCode);
    }

    [Fact]
    public async Task Add_ListsTheItemWithItsProduct_SoonestExpiryFirst()
    {
        var client = await SignUpWithFamilyAsync();

        var added = await AddAsync(client, Guid.NewGuid(), expiresOn: new DateOnly(2031, 5, 1), quantity: 2);
        await AddAsync(client, Guid.NewGuid(), expiresOn: Soon);

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        var items = await ListAsync(client);
        Assert.Equal([Soon, new DateOnly(2031, 5, 1)], items.Select(i => i.ExpiresOn));
        Assert.Equal([1, 2], items.Select(i => i.Quantity));
        Assert.Equal(new ProductResponse(FakeOpenFoodFacts.Milk, "Milk", "Farm", "1 l", null, null), items[0].Product);
    }

    [Fact]
    public async Task Add_Repeated_KeepsOneUnchangedItem()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 1);

        var retry = await AddAsync(client, id, quantity: 5);

        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(1, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Add_SimultaneousRetries_KeepOneItem()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => AddAsync(client, id)));

        Assert.All(responses, r => Assert.True(r.IsSuccessStatusCode, r.StatusCode.ToString()));
        Assert.Single(await ListAsync(client));
    }

    [Theory]
    [InlineData(FakeOpenFoodFacts.Unknown, HttpStatusCode.UnprocessableEntity)]
    [InlineData(FakeOpenFoodFacts.Nameless, HttpStatusCode.UnprocessableEntity)]
    [InlineData(FakeOpenFoodFacts.Down, HttpStatusCode.ServiceUnavailable)]
    [InlineData("not-a-barcode", HttpStatusCode.BadRequest)]
    public async Task Add_ProductNotAvailable_AddsNothing(string barcode, HttpStatusCode expected)
    {
        var client = await SignUpWithFamilyAsync();

        var response = await AddAsync(client, Guid.NewGuid(), barcode);

        Assert.Equal(expected, response.StatusCode);
        Assert.Empty(await ListAsync(client));
    }

    [Theory]
    [InlineData("""{"barcode":"4000000000013"}""")]
    [InlineData("""{"expiresOn":"2030-01-02"}""")]
    [InlineData("""{"barcode":"4000000000013","expiresOn":"2030-01-02","quantity":0}""")]
    public async Task Add_IncompleteRequest_IsRejected(string body)
    {
        var client = await SignUpWithFamilyAsync();

        var response = await client.PutAsync(
            $"/inventory/{Guid.NewGuid()}",
            new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(FakeOpenFoodFacts.CzechOil, "Rapeseed oils")]
    [InlineData(FakeOpenFoodFacts.EnglishJam, null)]
    public async Task Product_NamedInAnotherLanguage_GetsAnEnglishCategory(string barcode, string? expected)
    {
        var client = await SignUpWithFamilyAsync();

        var product = await client.GetFromJsonAsync<ProductResponse>($"/products/{barcode}");

        Assert.Equal(expected, product!.EnglishCategory);
    }

    [Fact]
    public async Task Product_IsFetchedOnce_HoweverTheBarcodeIsWritten()
    {
        var client = await SignUpWithFamilyAsync();

        var twelveDigits = await client.GetFromJsonAsync<ProductResponse>("/products/036000291452");
        var thirteenDigits = await client.GetFromJsonAsync<ProductResponse>($"/products/{FakeOpenFoodFacts.UpcCola}");

        Assert.Equal(twelveDigits, thirteenDigits);
        Assert.Equal(1, api.OpenFoodFacts.RequestsFor(FakeOpenFoodFacts.UpcCola));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheGivenFields()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 3);

        var response = await client.PatchAsJsonAsync($"/inventory/{id}", new { quantity = 2 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(await ListAsync(client));
        Assert.Equal((2, Soon), (item.Quantity, item.ExpiresOn));
    }

    [Fact]
    public async Task Remove_HidesTheItem_AndALateRetryDoesNotRestoreIt()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id);

        var first = await client.DeleteAsync($"/inventory/{id}");
        var second = await client.DeleteAsync($"/inventory/{id}");
        await AddAsync(client, id);

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        Assert.Empty(await ListAsync(client));
    }

    [Fact]
    public async Task OtherFamily_CannotReadOrChangeAnItem()
    {
        var owner = await SignUpWithFamilyAsync();
        var stranger = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(owner, id, quantity: 3);

        var add = await AddAsync(stranger, id);
        var update = await stranger.PatchAsJsonAsync($"/inventory/{id}", new { quantity = 9 });
        var remove = await stranger.DeleteAsync($"/inventory/{id}");

        Assert.Equal(HttpStatusCode.Conflict, add.StatusCode);
        Assert.DoesNotContain("Milk", await add.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, remove.StatusCode);
        Assert.Empty(await ListAsync(stranger));
        Assert.Equal(3, Assert.Single(await ListAsync(owner)).Quantity);
    }

    private static Task<HttpResponseMessage> AddAsync(
        HttpClient client,
        Guid id,
        string barcode = FakeOpenFoodFacts.Milk,
        DateOnly? expiresOn = null,
        int quantity = 1)
    {
        return client.PutAsJsonAsync($"/inventory/{id}", new { barcode, expiresOn = expiresOn ?? Soon, quantity });
    }

    private static async Task<List<ItemResponse>> ListAsync(HttpClient client)
    {
        return (await client.GetFromJsonAsync<List<ItemResponse>>("/inventory"))!;
    }

    private async Task<HttpClient> SignUpWithFamilyAsync()
    {
        var (client, _) = await api.SignUpAsync();
        (await client.PostAsJsonAsync("/families", new { name = "Home" })).EnsureSuccessStatusCode();
        return client;
    }
}