using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

public record ProductResponse(
    string Barcode,
    string Name,
    string? Brand,
    string? PackageSize,
    string? ImageUrl,
    string? EnglishCategory)
{
    public static ProductResponse From(Product product)
    {
        return new ProductResponse(
            product.Barcode,
            product.Name,
            product.Brand,
            product.PackageSize,
            product.ImageUrl,
            product.EnglishCategory);
    }
}