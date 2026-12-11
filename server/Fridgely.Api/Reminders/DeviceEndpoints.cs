using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Families;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Reminders;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var devices = app.MapGroup("/devices").RequireAuthorization();

        devices.MapPut("/", Register);
        devices.MapDelete("/", Unregister);
    }

    /// <summary>
    /// Safe to repeat. A phone that someone else used before moves to the caller.
    /// </summary>
    private static async Task<NoContent> Register(
        RegisterDeviceRequest request, ClaimsPrincipal principal, AppDbContext db)
    {
        var userId = principal.GetUserId();

        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "PushDevices" ("Id", "UserId", "Token")
            VALUES ({Guid.CreateVersion7()}, {userId}, {request.Token})
            ON CONFLICT ("Token") DO UPDATE SET "UserId" = excluded."UserId"
            """);

        // Reminders go out in the morning where the family is.
        if (request.TimeZone is { } timeZone && TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out _))
        {
            var familyId = await db.FindFamilyIdAsync(principal);

            await db.Families
                .Where(f => f.Id == familyId)
                .ExecuteUpdateAsync(set => set.SetProperty(f => f.TimeZone, timeZone));
        }

        return TypedResults.NoContent();
    }

    private static async Task<NoContent> Unregister(string token, ClaimsPrincipal principal, AppDbContext db)
    {
        var userId = principal.GetUserId();

        await db.PushDevices
            .Where(d => d.Token == token && d.UserId == userId)
            .ExecuteDeleteAsync();

        return TypedResults.NoContent();
    }
}