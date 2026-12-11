using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Products;

/// <summary>Looks products up in our database first, then in Open Food Facts.</summary>
public class ProductCatalog(IRepository<Product> products, OpenFoodFactsClient openFoodFacts)
{
    /// <param name="barcode">A normalized barcode.</param>
    public async Task<Product?> FindAsync(string barcode, CancellationToken cancellationToken)
    {
        var known = await products.SingleOrDefaultAsync(p => p.Barcode == barcode, cancellationToken);

        if (known is not null)
        {
            return known;
        }

        var found = await openFoodFacts.FindAsync(barcode, cancellationToken);

        if (found is null)
        {
            return null;
        }

        found.DetailsFetchedAt = DateTimeOffset.UtcNow;

        try
        {
            await products.InsertAsync(found, cancellationToken: cancellationToken);
            return found;
        }

        // Someone else scanned the same new product at the same moment.
        catch (DbUpdateException e) when (e.IsUniqueViolation())
        {
            products.Detach(found);
            return await products.SingleAsync(p => p.Barcode == barcode, cancellationToken);
        }
    }

    /// <summary>
    /// Reads the package amount, Nutri-Score and nutrition of a product saved before we kept them.
    /// They are extras: if Open Food Facts cannot be reached, the product stays as it is and is tried again next time.
    /// </summary>
    public async Task FetchMissingDetailsAsync(Product product, CancellationToken cancellationToken)
    {
        if (product.DetailsFetchedAt is not null)
        {
            return;
        }

        Product? found;

        try
        {
            found = await openFoodFacts.FindAsync(product.Barcode, cancellationToken);
        }
        catch (ProductSourceUnavailableException)
        {
            return;
        }

        // A product gone from Open Food Facts keeps what we have.
        if (found is not null)
        {
            product.PackageAmount = found.PackageAmount;
            product.PackageUnit = found.PackageUnit;
            product.NutriScore = found.NutriScore;
            product.Nutrition = found.Nutrition;
        }

        product.DetailsFetchedAt = DateTimeOffset.UtcNow;
        await products.SaveChangesAsync(cancellationToken);
    }
}