using System.Net.Http.Headers;

namespace Fridgely.Api.Reminders;

public static class ReminderRegistration
{
    public static void AddReminders(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ReminderOptions>(configuration.GetSection(ReminderOptions.Section));
        services.AddHttpClient<ExpoPushClient>(client =>
        {
            client.BaseAddress = new Uri("https://exp.host/--/api/v2/");

            // Only needed if "enhanced push security" is turned on at expo.dev.
            if (configuration["Expo:AccessToken"] is { Length: > 0 } token)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        });
        services.AddScoped<ReminderJob>();
        services.AddHostedService<ReminderService>();
    }
}