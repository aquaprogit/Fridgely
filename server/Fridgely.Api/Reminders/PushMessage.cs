namespace Fridgely.Api.Reminders;

/// <summary>A notification for one phone, as Expo's push service takes it.</summary>
public record PushMessage(string To, string Title, string Body)
{
    /// <summary>Gets the Android notification channel, which the app creates under the same name.</summary>
    public string ChannelId => "expiry";

    public string Sound => "default";
}