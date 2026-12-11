using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Fridgely.Api.Tests;

/// <summary>Stands in for Expo's push service, so tests never send anything.</summary>
public class FakeExpo : HttpMessageHandler
{
    private readonly List<SentMessage> _sent = [];

    public bool Down { get; set; }

    /// <summary>Gets the tokens of phones the app has been removed from.</summary>
    public HashSet<string> Gone { get; } = [];

    public List<SentMessage> SentTo(string token)
    {
        lock (_sent)
        {
            return [.. _sent.Where(m => m.To == token)];
        }
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (Down)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }

        var body = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);

        if (request.RequestUri!.AbsolutePath.EndsWith("/getReceipts", StringComparison.Ordinal))
        {
            var receipts = body.GetProperty("ids").EnumerateArray()
                .Select(id => id.GetString()!)
                .ToDictionary(id => id, id => Result(id[..id.LastIndexOf('/')]));

            return Json(new { data = receipts });
        }

        var messages = body.Deserialize<List<SentMessage>>(JsonSerializerOptions.Web)!;

        lock (_sent)
        {
            _sent.AddRange(messages);
        }

        // The ID names the phone, so that its receipt can be answered later.
        return Json(new { data = messages.Select(m => new { status = "ok", id = $"{m.To}/{Guid.NewGuid():N}" }) });
    }

    private static HttpResponseMessage Json(object body)
    {
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body) };
    }

    private object Result(string token)
    {
        return Gone.Contains(token)
            ? new { status = "error", details = new { error = "DeviceNotRegistered" } }
            : new { status = "ok" };
    }
}