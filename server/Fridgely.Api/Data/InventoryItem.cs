namespace Fridgely.Api.Data;

/// <summary>Packages of one product with the same expiry date, stored by a family.</summary>
public class InventoryItem
{
    public const int QuantityPrecision = 7;
    public const int QuantityScale = 3;

    /// <summary>Gets or sets the ID chosen by the app, so that a retried upload adds nothing.</summary>
    public Guid Id { get; set; }

    public Guid FamilyId { get; set; }

    public Family Family { get; set; } = null!;

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public DateOnly ExpiresOn { get; set; }

    /// <summary>
    /// Gets or sets how many packages are left. A fraction is an opened package:
    /// 2.75 is two full packages and one three quarters full.
    /// </summary>
    public decimal Quantity { get; set; }

    public DateTimeOffset AddedAt { get; set; }

    /// <summary>
    /// Gets or sets the expiry date the family was last warned about in advance.
    /// A date, not a flag, so that changing <see cref="ExpiresOn"/> warns again.
    /// </summary>
    public DateOnly? SoonRemindedFor { get; set; }

    /// <summary>Gets or sets the expiry date the family was last reminded of on the day itself.</summary>
    public DateOnly? DayRemindedFor { get; set; }

    /// <summary>
    /// Gets or sets when the item was removed. The row is kept, so a late retry cannot bring it back.
    /// </summary>
    public DateTimeOffset? RemovedAt { get; set; }

    /// <summary>Gets or sets why the item was removed. Null for items removed before reasons were kept.</summary>
    public RemovalReason? RemovalReason { get; set; }
}