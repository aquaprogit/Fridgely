using System.Security.Claims;
using Fridgely.Api.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fridgely.Api.Families;

public static class FamilyEndpoints
{
    public const string JoinRateLimit = "join-family";

    public static void MapFamilyEndpoints(this IEndpointRouteBuilder app)
    {
        var families = app.MapGroup("/families").RequireAuthorization();

        families.MapPost("/", Create);
        families.MapPost("/join", Join).RequireRateLimiting(JoinRateLimit);
        families.MapGet("/current", GetCurrent);
    }

    private static async Task<Results<Created<FamilyResponse>, ProblemHttpResult>> Create(
        CreateFamilyRequest request, ClaimsPrincipal principal, UserManager<User> users, AppDbContext db)
    {
        var userId = Guid.Parse(users.GetUserId(principal)!);
        var now = DateTimeOffset.UtcNow;
        var family = new Family
        {
            Name = request.Name.Trim(),
            InviteCode = InviteCode.Generate(),
            CreatedAt = now,
            Members = [new FamilyMember { UserId = userId, JoinedAt = now }],
        };
        db.Families.Add(family);

        if (!await TrySaveMembershipAsync(db, userId))
        {
            return AlreadyInFamily();
        }

        return TypedResults.Created("/families/current", await LoadAsync(db, family.Id));
    }

    private static async Task<Results<Ok<FamilyResponse>, ProblemHttpResult>> Join(
        JoinFamilyRequest request, ClaimsPrincipal principal, UserManager<User> users, AppDbContext db)
    {
        var userId = Guid.Parse(users.GetUserId(principal)!);
        var code = InviteCode.Normalize(request.InviteCode);
        var familyId = await db.Families
            .Where(f => f.InviteCode == code)
            .Select(f => (Guid?)f.Id)
            .SingleOrDefaultAsync();

        if (familyId is null)
        {
            return TypedResults.Problem("No family has this invite code.", statusCode: StatusCodes.Status404NotFound);
        }

        db.FamilyMembers.Add(new FamilyMember
        {
            FamilyId = familyId.Value,
            UserId = userId,
            JoinedAt = DateTimeOffset.UtcNow,
        });

        if (!await TrySaveMembershipAsync(db, userId))
        {
            return AlreadyInFamily();
        }

        return TypedResults.Ok(await LoadAsync(db, familyId.Value));
    }

    private static async Task<Results<Ok<FamilyResponse>, NotFound>> GetCurrent(
        ClaimsPrincipal principal, UserManager<User> users, AppDbContext db)
    {
        var userId = Guid.Parse(users.GetUserId(principal)!);
        var familyId = await db.FamilyMembers
            .Where(m => m.UserId == userId)
            .Select(m => (Guid?)m.FamilyId)
            .SingleOrDefaultAsync();

        return familyId is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(await LoadAsync(db, familyId.Value));
    }

    /// <returns>False if the user already belongs to a family.</returns>
    private static async Task<bool> TrySaveMembershipAsync(AppDbContext db, Guid userId)
    {
        if (await db.FamilyMembers.AnyAsync(m => m.UserId == userId))
        {
            return false;
        }

        try
        {
            await db.SaveChangesAsync();
            return true;
        }

        // Two requests at once can both pass the check above. The database stops the second one.
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            TableName: "FamilyMembers",
        })
        {
            return false;
        }
    }

    private static ProblemHttpResult AlreadyInFamily() =>
        TypedResults.Problem("You already belong to a family.", statusCode: StatusCodes.Status409Conflict);

    private static Task<FamilyResponse> LoadAsync(AppDbContext db, Guid familyId) =>
        db.Families
            .Where(f => f.Id == familyId)
            .Select(f => new FamilyResponse(
                f.Id,
                f.Name,
                f.InviteCode,
                f.Members
                    .OrderBy(m => m.JoinedAt)
                    .Select(m => new MemberResponse(m.UserId, m.User.Email!))
                    .ToList()))
            .SingleAsync();
}