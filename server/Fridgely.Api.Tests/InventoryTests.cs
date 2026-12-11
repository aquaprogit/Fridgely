using System.Net;
using System.Net.Http.Json;
using System.Text;
using Fridgely.Api.Data;
using Fridgely.Api.Inventory;
using Fridgely.Api.Products;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Tests;

public class InventoryTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static readonly DateOnly Soon = new DateOnly(2030, 1, 2);

    private static readonly ProductResponse MilkProduct = new(
        FakeOpenFoodFacts.Milk,
        "Milk",
        "Farm",
        "1 l",
        null,
        null,
        1000,
        "ml",
        "b",
        new NutritionResponse(64, 3.4m, 3.6m, null, 4.8m, null, null, null, 88));

    [Theory]
    [InlineData("GET", "/inventory")]
    [InlineData("PUT", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("PATCH", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("DELETE", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("GET", "/inventory/8f0c1b0e-0000-0000-0000-000000000001")]
    [InlineData("PUT", "/inventory/8f0c1b0e-0000-0000-0000-000000000001/uses/8f0c1b0e-0000-0000-0000-000000000002")]
    [InlineData("DELETE", "/inventory/8f0c1b0e-0000-0000-0000-000000000001/uses/8f0c1b0e-0000-0000-0000-000000000002")]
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
        Assert.Equal(MilkProduct, items[0].Product);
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

    [Fact]
    public async Task Product_WithoutUsableDetails_HasNone()
    {
        var client = await SignUpWithFamilyAsync();

        // Its amount is in an unexpected unit, its Nutri-Score unknown and its nutrition empty.
        var product = await client.GetFromJsonAsync<ProductResponse>($"/products/{FakeOpenFoodFacts.EnglishJam}");

        Assert.Equal((null, null, null, null), (product!.PackageAmount, product.PackageUnit, product.NutriScore, product.Nutrition));
    }

    [Fact]
    public async Task Get_ReturnsTheItemWithNutrition()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 2);

        var item = await client.GetFromJsonAsync<ItemResponse>($"/inventory/{id}");

        Assert.Equal(new ItemResponse(id, MilkProduct, Soon, 2), item);
    }

    [Fact]
    public async Task Get_ProductSavedBeforeDetailsWereKept_ReadsThemOnce()
    {
        var client = await SignUpWithFamilyAsync();
        await api.WithTableAsync<Product, bool>(products =>
            products.InsertAsync(new Product { Barcode = FakeOpenFoodFacts.Butter, Name = "Butter" }));
        var id = Guid.NewGuid();
        await AddAsync(client, id, FakeOpenFoodFacts.Butter);

        var listed = Assert.Single(await ListAsync(client));
        var first = await client.GetFromJsonAsync<ItemResponse>($"/inventory/{id}");
        var second = await client.GetFromJsonAsync<ItemResponse>($"/inventory/{id}");

        Assert.Null(listed.Product.Nutrition);
        Assert.Equal((82m, 0.5m), (first!.Product.Nutrition!.Fat, first.Product.Nutrition.Fiber));
        Assert.Equal((250m, "g", null), (first.Product.PackageAmount, first.Product.PackageUnit, first.Product.NutriScore));
        Assert.Equal(first.Product, second!.Product);
        Assert.Equal(1, api.OpenFoodFacts.RequestsFor(FakeOpenFoodFacts.Butter));
    }

    [Fact]
    public async Task Get_RemovedItem_IsNotFound()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id);
        await client.DeleteAsync($"/inventory/{id}");

        var response = await client.GetAsync($"/inventory/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_AcceptsAnOpenedPackage()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 3);

        await client.PatchAsJsonAsync($"/inventory/{id}", new { quantity = 1.5 });

        Assert.Equal(1.5m, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Use_SubtractsTheAmount()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 2);

        var half = await UseAsync(client, id, Guid.NewGuid(), 0.5m);
        var quarter = await UseAsync(client, id, Guid.NewGuid(), 0.25m);

        Assert.Equal(1.5m, (await half.Content.ReadFromJsonAsync<ItemResponse>())!.Quantity);
        Assert.Equal(1.25m, (await quarter.Content.ReadFromJsonAsync<ItemResponse>())!.Quantity);
        Assert.Equal(1.25m, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Use_Repeated_SubtractsOnce()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        var useId = Guid.NewGuid();
        await AddAsync(client, id, quantity: 2);

        await UseAsync(client, id, useId, 0.5m);
        var retry = await UseAsync(client, id, useId, 0.5m);

        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(1.5m, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Use_ManyAtOnce_AllCount()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id, quantity: 3);

        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => UseAsync(client, id, Guid.NewGuid(), 0.25m)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1m, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Use_MoreThanIsLeft_RemovesTheItemAsUsed()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        var lastUse = Guid.NewGuid();
        await AddAsync(client, id);
        await UseAsync(client, id, Guid.NewGuid(), 0.5m);

        var response = await UseAsync(client, id, lastUse, 5);

        Assert.Equal(0m, (await response.Content.ReadFromJsonAsync<ItemResponse>())!.Quantity);
        Assert.Empty(await ListAsync(client));
        Assert.Equal(RemovalReason.Used, await RemovalReasonAsync(id));
        Assert.Equal(0.5m, await api.WithTableAsync<ItemUse, decimal>(uses => uses.Where(u => u.Id == lastUse).Select(u => u.Amount).SingleAsync()));
    }

    [Theory]
    [InlineData("""{"amount":0}""")]
    [InlineData("""{}""")]
    public async Task Use_InvalidAmount_IsRejected(string body)
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id);

        var response = await client.PutAsync(
            $"/inventory/{id}/uses/{Guid.NewGuid()}",
            new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(1m, Assert.Single(await ListAsync(client)).Quantity);
    }

    [Fact]
    public async Task Use_SameIdForAnotherItem_IsRejected()
    {
        var client = await SignUpWithFamilyAsync();
        var (first, second, useId) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        await AddAsync(client, first);
        await AddAsync(client, second);
        await UseAsync(client, first, useId, 0.5m);

        var response = await UseAsync(client, second, useId, 0.5m);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Undo_PutsBackTheAmountAndTheFinishedItem_Once()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        var useId = Guid.NewGuid();
        await AddAsync(client, id);
        await UseAsync(client, id, useId, 1);

        var undo = await client.DeleteAsync($"/inventory/{id}/uses/{useId}");
        var again = await client.DeleteAsync($"/inventory/{id}/uses/{useId}");
        var lateRetry = await UseAsync(client, id, useId, 1);

        Assert.Equal(HttpStatusCode.OK, undo.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lateRetry.StatusCode);
        Assert.Equal(1m, Assert.Single(await ListAsync(client)).Quantity);
        Assert.Null(await RemovalReasonAsync(id));
    }

    [Fact]
    public async Task Undo_AfterTheItemWasThrownAway_IsRefused()
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        var useId = Guid.NewGuid();
        await AddAsync(client, id, quantity: 2);
        await UseAsync(client, id, useId, 0.5m);
        await client.DeleteAsync($"/inventory/{id}?reason=discarded");

        var undo = await client.DeleteAsync($"/inventory/{id}/uses/{useId}");

        Assert.Equal(HttpStatusCode.Conflict, undo.StatusCode);
        Assert.Empty(await ListAsync(client));
    }

    [Theory]
    [InlineData("discarded", RemovalReason.Discarded)]
    [InlineData("Used", RemovalReason.Used)]
    [InlineData(null, null)]
    public async Task Remove_KeepsTheFirstReason(string? reason, RemovalReason? expected)
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id);

        var response = await client.DeleteAsync(reason is null ? $"/inventory/{id}" : $"/inventory/{id}?reason={reason}");
        await client.DeleteAsync($"/inventory/{id}?reason=used");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(expected, await RemovalReasonAsync(id));
    }

    [Theory]
    [InlineData("eaten")]
    [InlineData("1")]
    public async Task Remove_UnknownReason_IsRejected(string reason)
    {
        var client = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        await AddAsync(client, id);

        var response = await client.DeleteAsync($"/inventory/{id}?reason={reason}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Single(await ListAsync(client));
    }

    [Fact]
    public async Task OtherFamily_CannotReadUseOrUndo()
    {
        var owner = await SignUpWithFamilyAsync();
        var stranger = await SignUpWithFamilyAsync();
        var id = Guid.NewGuid();
        var useId = Guid.NewGuid();
        await AddAsync(owner, id, quantity: 3);
        await UseAsync(owner, id, useId, 1);

        var get = await stranger.GetAsync($"/inventory/{id}");
        var use = await UseAsync(stranger, id, Guid.NewGuid(), 1);
        var undo = await stranger.DeleteAsync($"/inventory/{id}/uses/{useId}");

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, use.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, undo.StatusCode);
        Assert.Equal(2m, Assert.Single(await ListAsync(owner)).Quantity);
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

    private static Task<HttpResponseMessage> UseAsync(HttpClient client, Guid id, Guid useId, decimal amount)
    {
        return client.PutAsJsonAsync($"/inventory/{id}/uses/{useId}", new { amount });
    }

    private static async Task<List<ItemResponse>> ListAsync(HttpClient client)
    {
        return (await client.GetFromJsonAsync<List<ItemResponse>>("/inventory"))!;
    }

    private Task<RemovalReason?> RemovalReasonAsync(Guid id)
    {
        return api.WithTableAsync<InventoryItem, RemovalReason?>(
            inventory => inventory.Where(i => i.Id == id).Select(i => i.RemovalReason).SingleAsync());
    }

    private async Task<HttpClient> SignUpWithFamilyAsync()
    {
        var (client, _) = await api.SignUpAsync();
        (await client.PostAsJsonAsync("/families", new { name = "Home" })).EnsureSuccessStatusCode();
        return client;
    }
}