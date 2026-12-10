using Microsoft.AspNetCore.Http.HttpResults;

namespace Fridgely.Api.Products;

public static class ProductProblems
{
    public static ProblemHttpResult InvalidBarcode()
    {
        return TypedResults.Problem("This is not a product barcode.", statusCode: StatusCodes.Status400BadRequest);
    }

    public static ProblemHttpResult Unknown(int statusCode)
    {
        return TypedResults.Problem("Open Food Facts doesn't know this barcode.", statusCode: statusCode);
    }

    public static ProblemHttpResult SourceUnavailable()
    {
        return TypedResults.Problem(
            "Open Food Facts could not be reached. Try again shortly.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}