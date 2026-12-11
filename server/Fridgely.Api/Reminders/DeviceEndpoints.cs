using System.Security.Claims;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Fridgely.Api.Families;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Reminders;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/devices").RequireAuthorization();

        group.MapPut("/", Register);
        group.MapDelete("/", Unregister);
    }

    /// <summary>
    /// Safe to repeat. A phone that someone else used before moves to the caller.
    /// </summary>
    private static async Task<NoContent> Register(
        RegisterDeviceRequest request,
        ClaimsPrincipal principal,
        IRepository<PushDevice> devices,
        IRepository<FamilyMember> members,
        IRepository<Family> families)
    {
        var userId = principal.GetUserId();

        await devices.UpsertAsync(
            new PushDevice { Token = request.Token, UserId = userId },
            match: d => d.Token == request.Token,
            update: d => d.UserId = userId);

        // Reminders go out in the morning where the family is.
        if (request.TimeZone is { } timeZone && TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out _))
        {
            var familyId = await members.FindFamilyIdAsync(principal);

            await families
                .Where(f => f.Id == familyId)
                .ExecuteUpdateAsync(set => set.SetProperty(f => f.TimeZone, timeZone));
        }

        return TypedResults.NoContent();
    }

    private static async Task<NoContent> Unregister(
        string token, ClaimsPrincipal principal, IRepository<PushDevice> devices)
    {
        var userId = principal.GetUserId();

        await devices
            .Where(d => d.Token == token && d.UserId == userId)
            .ExecuteDeleteAsync();

        return TypedResults.NoContent();
    }
}