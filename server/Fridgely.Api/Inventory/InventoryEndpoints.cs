using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Families;
using Fridgely.Api.Products;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fridgely.Api.Inventory;

public static class InventoryEndpoints
{
    public static void MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var inventory = app.MapGroup("/inventory").RequireAuthorization();

        inventory.MapGet("/", List);
        inventory.MapPut("/{id:guid}", Add);
        inventory.MapPatch("/{id:guid}", Update);
        inventory.MapDelete("/{id:guid}", Remove);
    }

    private static async Task<Results<Ok<List<ItemResponse>>, ProblemHttpResult>> List(
        ClaimsPrincipal principal,
        AppDbContext db)
    {
        if (await db.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var items = await db.InventoryItems
            .Include(i => i.Product)
            .Where(i => i.FamilyId == familyId && i.RemovedAt == null)
            .OrderBy(i => i.ExpiresOn)
            .ThenBy(i => i.AddedAt)
            .ToListAsync();

        return TypedResults.Ok(items.Select(ItemResponse.From).ToList());
    }

    /// <summary>Safe to repeat: an item that already exists is returned unchanged.</summary>
    private static async Task<Results<Created<ItemResponse>, Ok<ItemResponse>, ProblemHttpResult>> Add(
        Guid id,
        AddItemRequest request,
        ClaimsPrincipal principal,
        AppDbContext db,
        ProductCatalog catalog,
        CancellationToken cancellationToken)
    {
        if (await db.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        if (await FindAnyAsync(db, id) is { } existing)
        {
            return existing.FamilyId == familyId ? TypedResults.Ok(ItemResponse.From(existing)) : IdTaken();
        }

        if (Barcode.Normalize(request.Barcode) is not { } barcode)
        {
            return ProductProblems.InvalidBarcode();
        }

        Product? product;

        try
        {
            product = await catalog.FindAsync(barcode, cancellationToken);
        }
        catch (ProductSourceUnavailableException)
        {
            return ProductProblems.SourceUnavailable();
        }

        if (product is null)
        {
            // Not 404: the address is fine, the content cannot be accepted.
            return ProductProblems.Unknown(StatusCodes.Status422UnprocessableEntity);
        }

        var item = new InventoryItem
        {
            Id = id,
            FamilyId = familyId,
            Product = product,
            ExpiresOn = request.ExpiresOn!.Value,
            Quantity = request.Quantity,
            AddedAt = DateTimeOffset.UtcNow,
        };
        db.InventoryItems.Add(item);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        // The same upload arrived twice at once.
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        })
        {
            db.Entry(item).State = EntityState.Detached;
            var winner = await FindAnyAsync(db, id);

            return winner?.FamilyId == familyId ? TypedResults.Ok(ItemResponse.From(winner)) : IdTaken();
        }

        return TypedResults.Created($"/inventory/{id}", ItemResponse.From(item));
    }

    private static async Task<Results<Ok<ItemResponse>, NotFound, ProblemHttpResult>> Update(
        Guid id,
        UpdateItemRequest request,
        ClaimsPrincipal principal,
        AppDbContext db)
    {
        if (await db.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var item = await FindAnyAsync(db, id);

        if (item is null || item.FamilyId != familyId || item.RemovedAt is not null)
        {
            return TypedResults.NotFound();
        }

        item.ExpiresOn = request.ExpiresOn ?? item.ExpiresOn;
        item.Quantity = request.Quantity ?? item.Quantity;
        await db.SaveChangesAsync();

        return TypedResults.Ok(ItemResponse.From(item));
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> Remove(
        Guid id,
        ClaimsPrincipal principal,
        AppDbContext db)
    {
        if (await db.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var item = await FindAnyAsync(db, id);

        if (item is null || item.FamilyId != familyId)
        {
            return TypedResults.NotFound();
        }

        item.RemovedAt ??= DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    /// <summary>Finds an item of any family, removed or not. Callers must check the family.</summary>
    private static Task<InventoryItem?> FindAnyAsync(AppDbContext db, Guid id)
    {
        return db.InventoryItems.Include(i => i.Product).SingleOrDefaultAsync(i => i.Id == id);
    }

    private static ProblemHttpResult NoFamily()
    {
        return TypedResults.Problem("Create or join a family first.", statusCode: StatusCodes.Status403Forbidden);
    }

    private static ProblemHttpResult IdTaken()
    {
        return TypedResults.Problem("This item ID is already in use.", statusCode: StatusCodes.Status409Conflict);
    }
}