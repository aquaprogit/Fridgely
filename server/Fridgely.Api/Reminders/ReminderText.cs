using Fridgely.Api.Data;

namespace Fridgely.Api.Reminders;

public static class ReminderText
{
    private const int NamesShown = 3;

    public static string Title(int count) => count == 1 ? "1 item to use up" : $"{count} items to use up";

    /// <param name="items">Items expiring today or later.</param>
    public static string Body(IReadOnlyList<InventoryItem> items, DateOnly today)
    {
        var lines = items
            .OrderBy(i => i.ExpiresOn)
            .GroupBy(i => i.ExpiresOn.DayNumber - today.DayNumber)
            .Select(group => $"{When(group.Key)}: {Names([.. group.Select(i => Name(i.Product)).Distinct()])}");

        return string.Join('\n', lines);
    }

    private static string When(int days) => days switch
    {
        0 => "Today",
        1 => "Tomorrow",
        _ => $"In {days} days",
    };

    private static string Name(Product product) => product.EnglishCategory is { } category
        ? $"{product.Name} ({category})"
        : product.Name;

    private static string Names(List<string> names)
    {
        var shown = string.Join(", ", names.Take(NamesShown));

        return names.Count > NamesShown ? $"{shown} and {names.Count - NamesShown} more" : shown;
    }
}