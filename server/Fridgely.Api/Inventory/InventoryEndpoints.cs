using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Fridgely.Api.Families;
using Fridgely.Api.Products;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Inventory;

public static class InventoryEndpoints
{
    public static void MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/inventory").RequireAuthorization();

        group.MapGet("/", List);
        group.MapPut("/{id:guid}", Add);
        group.MapPatch("/{id:guid}", Update);
        group.MapDelete("/{id:guid}", Remove);
    }

    private static async Task<Results<Ok<List<ItemResponse>>, ProblemHttpResult>> List(
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<FamilyMember> members)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var items = await inventory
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
        IRepository<InventoryItem> inventory,
        IRepository<FamilyMember> members,
        ProductCatalog catalog,
        CancellationToken cancellationToken)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        if (await FindAnyAsync(inventory, id) is { } existing)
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
        try
        {
            await inventory.InsertAsync(item, cancellationToken: cancellationToken);
        }

        // The same upload arrived twice at once.
        catch (DbUpdateException e) when (e.IsUniqueViolation())
        {
            inventory.Detach(item);
            var winner = await FindAnyAsync(inventory, id);

            return winner?.FamilyId == familyId ? TypedResults.Ok(ItemResponse.From(winner)) : IdTaken();
        }

        return TypedResults.Created($"/inventory/{id}", ItemResponse.From(item));
    }

    private static async Task<Results<Ok<ItemResponse>, NotFound, ProblemHttpResult>> Update(
        Guid id,
        UpdateItemRequest request,
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<FamilyMember> members)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var item = await FindAnyAsync(inventory, id);

        if (item is null || item.FamilyId != familyId || item.RemovedAt is not null)
        {
            return TypedResults.NotFound();
        }

        item.ExpiresOn = request.ExpiresOn ?? item.ExpiresOn;
        item.Quantity = request.Quantity ?? item.Quantity;
        await inventory.SaveChangesAsync();

        return TypedResults.Ok(ItemResponse.From(item));
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> Remove(
        Guid id,
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<FamilyMember> members)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        var item = await FindAnyAsync(inventory, id);

        if (item is null || item.FamilyId != familyId)
        {
            return TypedResults.NotFound();
        }

        item.RemovedAt ??= DateTimeOffset.UtcNow;
        await inventory.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    /// <summary>Finds an item of any family, removed or not. Callers must check the family.</summary>
    private static Task<InventoryItem?> FindAnyAsync(IRepository<InventoryItem> inventory, Guid id)
    {
        return inventory.Include(i => i.Product).SingleOrDefaultAsync(i => i.Id == id);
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