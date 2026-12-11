using System.Net;
using System.Net.Http.Json;
using Fridgely.Api.Reminders;
using Microsoft.Extensions.DependencyInjection;

namespace Fridgely.Api.Tests;

public class ReminderTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static readonly DateOnly Today = new DateOnly(2030, 3, 10);
    private static readonly DateTimeOffset Morning = new DateTimeOffset(2030, 3, 10, 9, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("PUT", "/devices")]
    [InlineData("DELETE", "/devices?token=x")]
    public async Task SignedOutCaller_IsRejected(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path)
        {
            Content = JsonContent.Create(new { token = "x" }),
        };

        var response = await api.CreateClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Family_IsReminded_OnlyOfItsOwnFoodExpiringSoon()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        var (stranger, strangerToken) = await SignUpWithPhoneAsync();
        await AddAsync(client, Today.AddDays(3));
        await AddAsync(client, Today.AddDays(-1));
        await AddAsync(client, Today.AddDays(4));
        var removed = await AddAsync(client, Today);
        await client.DeleteAsync($"/inventory/{removed}");
        await AddAsync(stranger, Today, FakeOpenFoodFacts.CzechOil);

        await RunAsync(Morning);

        var message = Assert.Single(api.Expo.SentTo(token));
        Assert.Equal(("1 item to use up", "In 3 days: Milk", "expiry"), (message.Title, message.Body, message.ChannelId));
        Assert.Equal("Today: Olej (Rapeseed oils)", Assert.Single(api.Expo.SentTo(strangerToken)).Body);
    }

    [Fact]
    public async Task Item_IsMentionedInAdvance_AndAgainOnItsLastDay()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        await AddAsync(client, Today.AddDays(2));

        for (var day = 0; day <= 3; day++)
        {
            await RunAsync(Morning.AddDays(day));
            await RunAsync(Morning.AddDays(day).AddHours(5));
        }

        Assert.Equal(["In 2 days: Milk", "Today: Milk"], api.Expo.SentTo(token).Select(m => m.Body));
    }

    [Fact]
    public async Task ChangedExpiryDate_IsRemindedAgain()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        var id = await AddAsync(client, Today.AddDays(2));
        await RunAsync(Morning);

        await client.PatchAsJsonAsync($"/inventory/{id}", new { expiresOn = Today.AddDays(3) });
        await RunAsync(Morning.AddDays(1));

        Assert.Equal(["In 2 days: Milk", "In 2 days: Milk"], api.Expo.SentTo(token).Select(m => m.Body));
    }

    [Fact]
    public async Task Reminder_WaitsForMorningInTheFamilysTimeZone()
    {
        var (client, token) = await SignUpWithPhoneAsync("Asia/Tokyo");
        await AddAsync(client, Today.AddDays(1));

        // 08:59 and 09:00 in Tokyo, which is nine hours ahead of UTC.
        await RunAsync(Morning.AddHours(-9).AddMinutes(-1));
        Assert.Empty(api.Expo.SentTo(token));
        await RunAsync(Morning.AddHours(-9));

        Assert.Equal("Tomorrow: Milk", Assert.Single(api.Expo.SentTo(token)).Body);
    }

    [Fact]
    public async Task Reminder_NotAccepted_IsSentOnALaterRun()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        await AddAsync(client, Today);

        api.Expo.Down = true;
        await RunAsync(Morning);
        api.Expo.Down = false;
        await RunAsync(Morning.AddMinutes(5));

        Assert.Single(api.Expo.SentTo(token));
    }

    [Fact]
    public async Task Phone_WithoutTheApp_IsForgotten()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        await AddAsync(client, Today);
        await RunAsync(Morning);

        api.Expo.Gone.Add(token);
        await RunAsync(Morning.AddMinutes(20));
        await AddAsync(client, Today.AddDays(1));
        await RunAsync(Morning.AddDays(1));

        Assert.Single(api.Expo.SentTo(token));
    }

    [Fact]
    public async Task Phone_ReceivesTheRemindersOfWhoeverRegisteredItLast()
    {
        var (first, token) = await SignUpWithPhoneAsync();
        var (second, _) = await SignUpWithPhoneAsync();
        await AddAsync(first, Today);
        await AddAsync(second, Today, FakeOpenFoodFacts.CzechOil);

        await RegisterAsync(second, token);
        await RunAsync(Morning);

        Assert.Equal("Today: Olej (Rapeseed oils)", Assert.Single(api.Expo.SentTo(token)).Body);
    }

    [Fact]
    public async Task Register_SimultaneousRequests_AllSucceed()
    {
        var (client, _) = await SignUpWithPhoneAsync();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var token = $"ExponentPushToken[{Guid.NewGuid():N}]";

            var responses = await Task.WhenAll(
                Enumerable.Range(0, 5).Select(_ => client.PutAsJsonAsync("/devices", new { token })));

            Assert.All(responses, r => Assert.Equal(HttpStatusCode.NoContent, r.StatusCode));
        }
    }

    [Fact]
    public async Task Unregister_StopsReminders_ButNotForSomeoneElsesPhone()
    {
        var (client, token) = await SignUpWithPhoneAsync();
        var (other, otherToken) = await SignUpWithPhoneAsync();
        await AddAsync(client, Today);
        await AddAsync(other, Today);

        await client.DeleteAsync($"/devices?token={Uri.EscapeDataString(token)}");
        await client.DeleteAsync($"/devices?token={Uri.EscapeDataString(otherToken)}");
        await RunAsync(Morning);

        Assert.Empty(api.Expo.SentTo(token));
        Assert.Single(api.Expo.SentTo(otherToken));
    }

    private static async Task<Guid> AddAsync(
        HttpClient client, DateOnly expiresOn, string barcode = FakeOpenFoodFacts.Milk)
    {
        var id = Guid.NewGuid();
        (await client.PutAsJsonAsync($"/inventory/{id}", new { barcode, expiresOn })).EnsureSuccessStatusCode();
        return id;
    }

    private static async Task RegisterAsync(HttpClient client, string token, string timeZone = "UTC")
    {
        (await client.PutAsJsonAsync("/devices", new { token, timeZone })).EnsureSuccessStatusCode();
    }

    private async Task<(HttpClient Client, string Token)> SignUpWithPhoneAsync(string timeZone = "UTC")
    {
        var (client, _) = await api.SignUpAsync();
        (await client.PostAsJsonAsync("/families", new { name = "Home" })).EnsureSuccessStatusCode();
        var token = $"ExponentPushToken[{Guid.NewGuid():N}]";
        await RegisterAsync(client, token, timeZone);
        return (client, token);
    }

    private async Task RunAsync(DateTimeOffset now)
    {
        await using var scope = api.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ReminderJob>().RunAsync(now, CancellationToken.None);
    }
}