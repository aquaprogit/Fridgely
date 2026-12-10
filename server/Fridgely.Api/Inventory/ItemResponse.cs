using Fridgely.Api.Data;
using Fridgely.Api.Products;

namespace Fridgely.Api.Inventory;

public record ItemResponse(Guid Id, ProductResponse Product, DateOnly ExpiresOn, int Quantity)
{
    public static ItemResponse From(InventoryItem item)
    {
        return new ItemResponse(item.Id, ProductResponse.From(item.Product), item.ExpiresOn, item.Quantity);
    }
}