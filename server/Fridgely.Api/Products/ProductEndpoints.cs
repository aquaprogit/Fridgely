using Microsoft.AspNetCore.Http.HttpResults;

namespace Fridgely.Api.Products;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{barcode}", Find).RequireAuthorization();
    }

    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> Find(
        string barcode,
        ProductCatalog catalog,
        CancellationToken cancellationToken)
    {
        var normalized = Barcode.Normalize(barcode);

        if (normalized is null)
        {
            return ProductProblems.InvalidBarcode();
        }

        try
        {
            var product = await catalog.FindAsync(normalized, cancellationToken);

            return product is null
                ? ProductProblems.Unknown(StatusCodes.Status404NotFound)
                : TypedResults.Ok(ProductResponse.From(product));
        }
        catch (ProductSourceUnavailableException)
        {
            return ProductProblems.SourceUnavailable();
        }
    }
}