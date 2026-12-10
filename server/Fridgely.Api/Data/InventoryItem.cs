namespace Fridgely.Api.Data;

/// <summary>Packages of one product with the same expiry date, stored by a family.</summary>
public class InventoryItem
{
    /// <summary>Gets or sets the ID chosen by the app, so that a retried upload adds nothing.</summary>
    public Guid Id { get; set; }

    public Guid FamilyId { get; set; }

    public Family Family { get; set; } = null!;

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public DateOnly ExpiresOn { get; set; }

    public int Quantity { get; set; }

    public DateTimeOffset AddedAt { get; set; }

    /// <summary>
    /// Gets or sets when the item was removed. The row is kept, so a late retry cannot bring it back.
    /// </summary>
    public DateTimeOffset? RemovedAt { get; set; }
}