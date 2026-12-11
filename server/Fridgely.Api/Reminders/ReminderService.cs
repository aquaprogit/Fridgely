using Microsoft.Extensions.Options;

namespace Fridgely.Api.Reminders;

/// <summary>
/// Runs the daily job. It looks often, because each family's morning comes at a different time
/// and the server may have been off at that moment.
/// </summary>
public class ReminderService(
    IServiceScopeFactory scopes,
    IOptions<ReminderOptions> options,
    ILogger<ReminderService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            return;
        }

        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ReminderJob>()
                    .RunAsync(DateTimeOffset.UtcNow, stoppingToken);
            }

            // The database or Expo being down must not stop the server.
            catch (Exception e) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(e, "The reminder job failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}