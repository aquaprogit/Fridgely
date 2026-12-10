using System.Net;
using System.Net.Http.Json;
using Fridgely.Api.Families;

namespace Fridgely.Api.Tests;

public class FamilyTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    [Theory]
    [InlineData("GET", "/families/current")]
    [InlineData("POST", "/families")]
    [InlineData("POST", "/families/join")]
    public async Task SignedOutCaller_IsRejected(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path)
        {
            Content = JsonContent.Create(new { name = "Home", inviteCode = "ABCDEFGH" }),
        };

        var response = await api.CreateClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_ShortPassword_IsRejected()
    {
        var response = await api.CreateClient().PostAsJsonAsync(
            "/auth/register", new { email = "short@example.com", password = "seven77" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NewUser_HasNoFamily()
    {
        var (client, _) = await api.SignUpAsync();

        var response = await client.GetAsync("/families/current");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_MakesCallerTheOnlyMember()
    {
        var (client, email) = await api.SignUpAsync();

        var family = await CreateFamilyAsync(client, "  Home  ");

        Assert.Equal("Home", family.Name);
        Assert.Equal(InviteCode.Length, family.InviteCode.Length);
        Assert.Equal(email, Assert.Single(family.Members).Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankName_IsRejected(string name)
    {
        var (client, _) = await api.SignUpAsync();

        var response = await client.PostAsJsonAsync("/families", new { name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Join_AddsCallerToTheFamily_HoweverTheCodeIsTyped()
    {
        var (owner, ownerEmail) = await api.SignUpAsync();
        var (guest, guestEmail) = await api.SignUpAsync();
        var family = await CreateFamilyAsync(owner, "Home");
        var typed = $" {family.InviteCode[..4]}-{family.InviteCode[4..]} ".ToLowerInvariant();

        var response = await guest.PostAsJsonAsync("/families/join", new { inviteCode = typed });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var seenByOwner = await owner.GetFromJsonAsync<FamilyResponse>("/families/current");
        Assert.Equal([ownerEmail, guestEmail], seenByOwner!.Members.Select(m => m.Email));
    }

    [Fact]
    public async Task Join_UnknownCode_ReturnsNotFound()
    {
        var (client, _) = await api.SignUpAsync();

        // "0" is not in the code alphabet, so no family can have this one.
        var response = await client.PostAsJsonAsync("/families/join", new { inviteCode = "00000000" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Join_TooManyAttempts_IsThrottled()
    {
        var (client, _) = await api.SignUpAsync();
        var statuses = new List<HttpStatusCode>();

        for (var attempt = 0; attempt < 11; attempt++)
        {
            var response = await client.PostAsJsonAsync("/families/join", new { inviteCode = "00000000" });
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[^1]);
    }

    [Fact]
    public async Task UserInAFamily_CannotCreateOrJoinAnother()
    {
        var (first, _) = await api.SignUpAsync();
        var (second, _) = await api.SignUpAsync();
        await CreateFamilyAsync(first, "First");
        var other = await CreateFamilyAsync(second, "Second");

        var create = await first.PostAsJsonAsync("/families", new { name = "Third" });
        var join = await first.PostAsJsonAsync("/families/join", new { inviteCode = other.InviteCode });

        Assert.Equal(HttpStatusCode.Conflict, create.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, join.StatusCode);
    }

    [Fact]
    public async Task SimultaneousCreates_LeaveTheUserInOneFamily()
    {
        var (client, _) = await api.SignUpAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 5)
            .Select(i => client.PostAsJsonAsync("/families", new { name = $"Home {i}" })));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Family_ShowsNothingOfOtherFamilies()
    {
        var (first, firstEmail) = await api.SignUpAsync();
        var (second, _) = await api.SignUpAsync();
        var mine = await CreateFamilyAsync(first, "First");
        await CreateFamilyAsync(second, "Second");

        var seen = await first.GetFromJsonAsync<FamilyResponse>("/families/current");

        Assert.Equal(mine.Id, seen!.Id);
        Assert.Equal(firstEmail, Assert.Single(seen.Members).Email);
    }

    private static async Task<FamilyResponse> CreateFamilyAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/families", new { name });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<FamilyResponse>())!;
    }
}