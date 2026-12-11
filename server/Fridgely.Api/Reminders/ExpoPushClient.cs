namespace Fridgely.Api.Reminders;

public class ExpoPushClient(HttpClient http)
{
    /// <summary>The most messages Expo takes in one request.</summary>
    public const int MaxMessages = 100;

    /// <summary>The most receipts Expo returns for one request.</summary>
    public const int MaxReceipts = 1000;

    /// <returns>One result for each message, in the same order.</returns>
    public async Task<IReadOnlyList<PushResult>> SendAsync(
        IReadOnlyList<PushMessage> messages, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync("push/send", messages, cancellationToken);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<SendResponse>(cancellationToken))!.Data;
    }

    /// <returns>The receipts that are ready, by the ID given when sending.</returns>
    public async Task<IReadOnlyDictionary<string, PushResult>> GetReceiptsAsync(
        IReadOnlyList<string> ids, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync("push/getReceipts", new { ids }, cancellationToken);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ReceiptResponse>(cancellationToken))!.Data;
    }

    private sealed record SendResponse(List<PushResult> Data);

    private sealed record ReceiptResponse(Dictionary<string, PushResult> Data);
}