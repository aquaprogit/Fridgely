using Fridgely.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fridgely.Api.Products;

/// <summary>Looks products up in our database first, then in Open Food Facts.</summary>
public class ProductCatalog(AppDbContext db, OpenFoodFactsClient openFoodFacts)
{
    /// <param name="barcode">A normalized barcode.</param>
    public async Task<Product?> FindAsync(string barcode, CancellationToken cancellationToken)
    {
        var known = await db.Products.SingleOrDefaultAsync(p => p.Barcode == barcode, cancellationToken);

        if (known is not null)
        {
            return known;
        }

        var found = await openFoodFacts.FindAsync(barcode, cancellationToken);

        if (found is null)
        {
            return null;
        }

        db.Products.Add(found);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return found;
        }

        // Someone else scanned the same new product at the same moment.
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        })
        {
            db.Entry(found).State = EntityState.Detached;
            return await db.Products.SingleAsync(p => p.Barcode == barcode, cancellationToken);
        }
    }
}