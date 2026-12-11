using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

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
        CreateFamilyRequest request,
        ClaimsPrincipal principal,
        IRepository<Family> families,
        IRepository<FamilyMember> members)
    {
        var userId = principal.GetUserId();
        var now = DateTimeOffset.UtcNow;
        var family = new Family
        {
            Name = request.Name.Trim(),
            InviteCode = InviteCode.Generate(),
            CreatedAt = now,
            Members = [new FamilyMember { UserId = userId, JoinedAt = now }],
        };
        await families.InsertAsync(family, persist: false);

        if (!await TrySaveMembershipAsync(members, userId))
        {
            return AlreadyInFamily();
        }

        return TypedResults.Created("/families/current", await LoadAsync(families, family.Id));
    }

    private static async Task<Results<Ok<FamilyResponse>, ProblemHttpResult>> Join(
        JoinFamilyRequest request,
        ClaimsPrincipal principal,
        IRepository<Family> families,
        IRepository<FamilyMember> members)
    {
        var userId = principal.GetUserId();
        var code = InviteCode.Normalize(request.InviteCode);
        var familyId = await families
            .Where(f => f.InviteCode == code)
            .Select(f => (Guid?)f.Id)
            .SingleOrDefaultAsync();

        if (familyId is null)
        {
            return TypedResults.Problem("No family has this invite code.", statusCode: StatusCodes.Status404NotFound);
        }

        var membership = new FamilyMember
        {
            FamilyId = familyId.Value,
            UserId = userId,
            JoinedAt = DateTimeOffset.UtcNow,
        };
        await members.InsertAsync(membership, persist: false);

        if (!await TrySaveMembershipAsync(members, userId))
        {
            return AlreadyInFamily();
        }

        return TypedResults.Ok(await LoadAsync(families, familyId.Value));
    }

    private static async Task<Results<Ok<FamilyResponse>, NotFound>> GetCurrent(
        ClaimsPrincipal principal,
        IRepository<Family> families,
        IRepository<FamilyMember> members)
    {
        var familyId = await members.FindFamilyIdAsync(principal);

        return familyId is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(await LoadAsync(families, familyId.Value));
    }

    /// <returns>False if the user already belongs to a family.</returns>
    private static async Task<bool> TrySaveMembershipAsync(IRepository<FamilyMember> members, Guid userId)
    {
        if (await members.AnyAsync(m => m.UserId == userId))
        {
            return false;
        }

        try
        {
            await members.SaveChangesAsync();
            return true;
        }

        // Two requests at once can both pass the check above. The database stops the second one.
        catch (DbUpdateException e) when (e.IsUniqueViolation("FamilyMembers"))
        {
            return false;
        }
    }

    private static ProblemHttpResult AlreadyInFamily() =>
        TypedResults.Problem("You already belong to a family.", statusCode: StatusCodes.Status409Conflict);

    private static Task<FamilyResponse> LoadAsync(IRepository<Family> families, Guid familyId) =>
        families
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