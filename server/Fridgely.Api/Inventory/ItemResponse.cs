using Fridgely.Api.Data;
using Fridgely.Api.Products;

namespace Fridgely.Api.Inventory;

/// <param name="Quantity">Packages left. A fraction is an opened package. Zero once used up.</param>
public record ItemResponse(Guid Id, ProductResponse Product, DateOnly ExpiresOn, decimal Quantity)
{
    public static ItemResponse From(InventoryItem item)
    {
        return new ItemResponse(item.Id, ProductResponse.From(item.Product), item.ExpiresOn, item.Quantity);
    }
}