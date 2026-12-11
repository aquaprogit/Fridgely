namespace Fridgely.Api.Reminders;

/// <summary>Expo's answer about one notification: when it is sent, and again once it is delivered.</summary>
public record PushResult(string Status, string? Id, string? Message, PushResultDetails? Details)
{
    public bool Failed => Status != "ok";

    /// <summary>Gets a value indicating whether the app is gone from the phone.</summary>
    public bool DeviceGone => Details?.Error == "DeviceNotRegistered";
}