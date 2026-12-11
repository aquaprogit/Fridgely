namespace Fridgely.Api.Data;

/// <summary>Part of an item that was eaten or cooked. Kept after an undo, so a late retry cannot apply it again.</summary>
public class ItemUse
{
    /// <summary>Gets or sets the ID chosen by the app, so that a retried request subtracts nothing more.</summary>
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public InventoryItem Item { get; set; } = null!;

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    /// <summary>Gets or sets the packages subtracted: never more than were left.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets whether this use left nothing, which removed the item.</summary>
    public bool FinishedItem { get; set; }

    public DateTimeOffset UsedAt { get; set; }

    public DateTimeOffset? UndoneAt { get; set; }
}