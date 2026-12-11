using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

public record ProductResponse(
    string Barcode,
    string Name,
    string? Brand,
    string? PackageSize,
    string? ImageUrl,
    string? EnglishCategory,
    decimal? PackageAmount,
    string? PackageUnit,
    string? NutriScore,
    NutritionResponse? Nutrition)
{
    public static ProductResponse From(Product product)
    {
        return new ProductResponse(
            product.Barcode,
            product.Name,
            product.Brand,
            product.PackageSize,
            product.ImageUrl,
            product.EnglishCategory,
            product.PackageAmount,
            product.PackageUnit,
            product.NutriScore,
            NutritionResponse.From(product.Nutrition));
    }
}