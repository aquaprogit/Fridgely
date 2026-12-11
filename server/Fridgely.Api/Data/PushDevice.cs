namespace Fridgely.Api.Data;

/// <summary>A phone that receives its user's reminders.</summary>
public class PushDevice
{
    public const int TokenMaxLength = 200;

    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    /// <summary>Gets or sets the address of the phone at Expo's push service.</summary>
    public required string Token { get; set; }
}