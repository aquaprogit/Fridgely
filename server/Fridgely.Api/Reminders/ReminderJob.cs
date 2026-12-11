using Fridgely.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fridgely.Api.Reminders;

public class ReminderJob(
    AppDbContext db,
    ExpoPushClient push,
    IOptions<ReminderOptions> options,
    ILogger<ReminderJob> logger)
{
    // Expo has receipts ready after about 15 minutes and keeps them for a day.
    private static readonly TimeSpan ReceiptDelay = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan ReceiptLifetime = TimeSpan.FromDays(1);

    /// <summary>
    /// Safe to run as often as wanted: a family gets at most one reminder a day,
    /// and one that could not be sent is tried again on the next run.
    /// </summary>
    public async Task RunAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        // A family without a phone is left alone, so nothing counts as already said.
        var familyIds = await db.Families
            .Where(f => f.Members.Any(m => db.PushDevices.Any(d => d.UserId == m.UserId)))
            .Select(f => f.Id)
            .ToListAsync(cancellationToken);

        foreach (var familyId in familyIds)
        {
            try
            {
                await RemindAsync(familyId, now, cancellationToken);
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(e, "Could not remind family {FamilyId}", familyId);
            }

            db.ChangeTracker.Clear();
        }

        await CheckReceiptsAsync(now, cancellationToken);
    }

    private async Task RemindAsync(Guid familyId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var family = await db.Families.SingleAsync(f => f.Id == familyId, cancellationToken);
        var local = TimeZoneInfo.ConvertTime(now, TimeZoneInfo.FindSystemTimeZoneById(family.TimeZone ?? "UTC"));
        var today = DateOnly.FromDateTime(local.DateTime);

        if (local.Hour < options.Value.Hour || family.LastRemindedOn >= today)
        {
            return;
        }

        var soon = today.AddDays(options.Value.DaysBefore);
        var items = await db.InventoryItems
            .Include(i => i.Product)
            .Where(i => i.FamilyId == familyId && i.RemovedAt == null)
            .Where(i => i.ExpiresOn >= today && i.ExpiresOn <= soon)
            .Where(i => i.ExpiresOn == today
                ? i.DayRemindedFor == null || i.DayRemindedFor != i.ExpiresOn
                : i.SoonRemindedFor == null || i.SoonRemindedFor != i.ExpiresOn)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return;
        }

        var devices = await db.PushDevices
            .Where(d => db.FamilyMembers.Any(m => m.FamilyId == familyId && m.UserId == d.UserId))
            .ToListAsync(cancellationToken);
        var title = ReminderText.Title(items.Count);
        var body = ReminderText.Body(items, today);

        foreach (var batch in devices.Chunk(ExpoPushClient.MaxMessages))
        {
            var results = await push.SendAsync(
                [.. batch.Select(d => new PushMessage(d.Token, title, body))],
                cancellationToken);

            foreach (var (device, result) in batch.Zip(results))
            {
                if (!result.Failed)
                {
                    db.PushReceipts.Add(new PushReceipt { Id = result.Id!, DeviceId = device.Id, SentAt = now });
                }
                else
                {
                    HandleFailure(device, result);
                }
            }
        }

        family.LastRemindedOn = today;

        foreach (var item in items)
        {
            if (item.ExpiresOn == today)
            {
                item.DayRemindedFor = today;
            }
            else
            {
                item.SoonRemindedFor = item.ExpiresOn;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task CheckReceiptsAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        var expired = now - ReceiptLifetime;
        await db.PushReceipts.Where(r => r.SentAt < expired).ExecuteDeleteAsync(cancellationToken);

        var ready = now - ReceiptDelay;
        var pending = await db.PushReceipts
            .Include(r => r.Device)
            .Where(r => r.SentAt <= ready)
            .OrderBy(r => r.SentAt)
            .Take(ExpoPushClient.MaxReceipts)
            .ToListAsync(cancellationToken);

        if (pending.Count == 0)
        {
            return;
        }

        var results = await push.GetReceiptsAsync([.. pending.Select(r => r.Id)], cancellationToken);

        foreach (var receipt in pending)
        {
            if (!results.TryGetValue(receipt.Id, out var result))
            {
                continue;
            }

            db.PushReceipts.Remove(receipt);

            if (result.Failed)
            {
                HandleFailure(receipt.Device, result);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private void HandleFailure(PushDevice device, PushResult result)
    {
        if (result.DeviceGone)
        {
            db.PushDevices.Remove(device);
        }
        else
        {
            // Mostly a setup mistake, such as missing Android credentials.
            logger.LogWarning("A reminder was not delivered: {Error} {Message}", result.Details?.Error, result.Message);
        }
    }
}