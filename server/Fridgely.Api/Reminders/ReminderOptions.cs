namespace Fridgely.Api.Reminders;

public class ReminderOptions
{
    public const string Section = "Reminders";

    /// <summary>Gets or sets a value indicating whether the server sends reminders by itself.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the hour, in the family's time zone, from which the day's reminder goes out.</summary>
    public int Hour { get; set; } = 9;

    /// <summary>Gets or sets how many days before the expiry date to give the first warning.</summary>
    public int DaysBefore { get; set; } = 3;
}