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
}