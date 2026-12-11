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
        group.MapGet("/{id:guid}", Get);
        group.MapPut("/{id:guid}", Add);
        group.MapPatch("/{id:guid}", Update);
        group.MapDelete("/{id:guid}", Remove);
        group.MapPut("/{id:guid}/uses/{useId:guid}", Use);
        group.MapDelete("/{id:guid}/uses/{useId:guid}", Undo);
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

    /// <summary>One item, with the product's nutrition read first if we never had it.</summary>
    private static async Task<Results<Ok<ItemResponse>, NotFound, ProblemHttpResult>> Get(
        Guid id,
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

        var item = await FindAnyAsync(inventory, id);

        if (item is null || item.FamilyId != familyId || item.RemovedAt is not null)
        {
            return TypedResults.NotFound();
        }

        await catalog.FetchMissingDetailsAsync(item.Product, cancellationToken);

        return TypedResults.Ok(ItemResponse.From(item));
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
        item.Quantity = request.Quantity is { } quantity ? Math.Round(quantity, InventoryItem.QuantityScale) : item.Quantity;
        await inventory.SaveChangesAsync();

        return TypedResults.Ok(ItemResponse.From(item));
    }

    /// <param name="reason">"used" or "discarded".</param>
    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> Remove(
        Guid id,
        string? reason,
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<FamilyMember> members)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        RemovalReason? removalReason = null;

        if (reason is not null)
        {
            if (!Enum.TryParse<RemovalReason>(reason, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed)
                || reason.Any(char.IsAsciiDigit))
            {
                return TypedResults.Problem(
                    "The reason must be \"used\" or \"discarded\".", statusCode: StatusCodes.Status400BadRequest);
            }

            removalReason = parsed;
        }

        var item = await FindAnyAsync(inventory, id);

        if (item is null || item.FamilyId != familyId)
        {
            return TypedResults.NotFound();
        }

        // A repeated request keeps the first time and reason.
        if (item.RemovedAt is null)
        {
            item.RemovedAt = DateTimeOffset.UtcNow;
            item.RemovalReason = removalReason;
            await inventory.SaveChangesAsync();
        }

        return TypedResults.NoContent();
    }

    /// <summary>
    /// Subtracts part of an item. Safe to repeat: a use already recorded changes nothing.
    /// Uses by several people at once all count.
    /// </summary>
    private static async Task<Results<Ok<ItemResponse>, NotFound, ProblemHttpResult>> Use(
        Guid id,
        Guid useId,
        UseItemRequest request,
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<ItemUse> uses,
        IRepository<FamilyMember> members,
        CancellationToken cancellationToken)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        await using var transaction = await inventory.BeginTransactionAsync(cancellationToken);
        var item = await LockAsync(inventory, id, cancellationToken);

        if (item is null || item.FamilyId != familyId)
        {
            return TypedResults.NotFound();
        }

        if (await uses.SingleOrDefaultAsync(u => u.Id == useId, cancellationToken) is { } recorded)
        {
            return recorded.ItemId == id ? TypedResults.Ok(ItemResponse.From(item)) : UseIdTaken();
        }

        if (item.RemovedAt is not null)
        {
            return TypedResults.NotFound();
        }

        var amount = Math.Min(Math.Round(request.Amount!.Value, InventoryItem.QuantityScale), item.Quantity);
        var now = DateTimeOffset.UtcNow;
        item.Quantity -= amount;

        var use = new ItemUse
        {
            Id = useId,
            ItemId = id,
            UserId = principal.GetUserId(),
            Amount = amount,
            FinishedItem = item.Quantity == 0,
            UsedAt = now,
        };

        if (use.FinishedItem)
        {
            item.RemovedAt = now;
            item.RemovalReason = RemovalReason.Used;
        }

        try
        {
            await uses.InsertAsync(use, cancellationToken: cancellationToken);
        }

        // The same use ID was sent for another item at the same moment.
        catch (DbUpdateException e) when (e.IsUniqueViolation())
        {
            return UseIdTaken();
        }

        await transaction.CommitAsync(cancellationToken);

        return TypedResults.Ok(ItemResponse.From(item));
    }

    /// <summary>Puts back what a use subtracted, and the item if that use finished it. Safe to repeat.</summary>
    private static async Task<Results<Ok<ItemResponse>, NotFound, ProblemHttpResult>> Undo(
        Guid id,
        Guid useId,
        ClaimsPrincipal principal,
        IRepository<InventoryItem> inventory,
        IRepository<ItemUse> uses,
        IRepository<FamilyMember> members,
        CancellationToken cancellationToken)
    {
        if (await members.FindFamilyIdAsync(principal) is not { } familyId)
        {
            return NoFamily();
        }

        await using var transaction = await inventory.BeginTransactionAsync(cancellationToken);
        var item = await LockAsync(inventory, id, cancellationToken);
        var use = await uses.SingleOrDefaultAsync(u => u.Id == useId && u.ItemId == id, cancellationToken);

        if (item is null || item.FamilyId != familyId || use is null)
        {
            return TypedResults.NotFound();
        }

        if (use.UndoneAt is null)
        {
            // Removed some other way since, for example thrown away.
            if (item.RemovedAt is not null && !use.FinishedItem)
            {
                return TypedResults.Problem(
                    "This item has been removed since.", statusCode: StatusCodes.Status409Conflict);
            }

            item.Quantity += use.Amount;
            use.UndoneAt = DateTimeOffset.UtcNow;

            if (use.FinishedItem)
            {
                item.RemovedAt = null;
                item.RemovalReason = null;
            }

            await uses.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return TypedResults.Ok(ItemResponse.From(item));
    }

    /// <summary>
    /// Finds an item of any family, as <see cref="FindAnyAsync"/> does, and holds it until the transaction ends,
    /// so that requests changing its quantity take turns.
    /// </summary>
    private static async Task<InventoryItem?> LockAsync(
        IRepository<InventoryItem> inventory, Guid id, CancellationToken cancellationToken)
    {
        var locked = await inventory
            .FromSqlInterpolated($"""SELECT * FROM "InventoryItems" WHERE "Id" = {id} FOR UPDATE""")
            .ToListAsync(cancellationToken);

        return locked.Count == 0 ? null : await FindAnyAsync(inventory, id);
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

    private static ProblemHttpResult UseIdTaken()
    {
        return TypedResults.Problem("This use ID is already in use.", statusCode: StatusCodes.Status409Conflict);
    }

    private static ProblemHttpResult IdTaken()
    {
        return TypedResults.Problem("This item ID is already in use.", statusCode: StatusCodes.Status409Conflict);
    }
}