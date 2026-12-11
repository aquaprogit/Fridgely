using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Families;

/// <summary>Family data must always be filtered by the ID found here.</summary>
public static class CurrentFamily
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        return Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public static Task<Guid?> FindFamilyIdAsync(this IRepository<FamilyMember> members, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        return members
            .Where(m => m.UserId == userId)
            .Select(m => (Guid?)m.FamilyId)
            .SingleOrDefaultAsync();
    }
}