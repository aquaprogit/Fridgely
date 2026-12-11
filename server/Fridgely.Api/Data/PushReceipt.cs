namespace Fridgely.Api.Data;

/// <summary>A sent notification whose delivery has not been checked yet.</summary>
public class PushReceipt
{
    public const int IdMaxLength = 100;

    /// <summary>Gets or sets the ID Expo gave the notification.</summary>
    public required string Id { get; set; }

    public Guid DeviceId { get; set; }

    public PushDevice Device { get; set; } = null!;

    public DateTimeOffset SentAt { get; set; }
}