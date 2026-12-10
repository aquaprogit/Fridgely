using System.Security.Claims;
using Fridgely.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Families;

/// <summary>Family data must always be filtered by the ID found here.</summary>
public static class CurrentFamily
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        return Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public static Task<Guid?> FindFamilyIdAsync(this AppDbContext db, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        return db.FamilyMembers
            .Where(m => m.UserId == userId)
            .Select(m => (Guid?)m.FamilyId)
            .SingleOrDefaultAsync();
    }
}