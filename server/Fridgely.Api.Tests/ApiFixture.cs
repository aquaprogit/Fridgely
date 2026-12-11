using System.Net.Http.Headers;
using System.Net.Http.Json;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Fridgely.Api.Products;
using Fridgely.Api.Reminders;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Fridgely.Api.Tests;

/// <summary>The API running against a throwaway PostgreSQL container.</summary>
public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:18").Build();

    public FakeOpenFoodFacts OpenFoodFacts { get; } = new FakeOpenFoodFacts();

    public FakeExpo Expo { get; } = new FakeExpo();

    public async Task InitializeAsync()
    {
        await _database.StartAsync();

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _database.DisposeAsync();
    }

    /// <summary>Registers a new user and returns a client signed in as them.</summary>
    public async Task<(HttpClient Client, string Email)> SignUpAsync()
    {
        var client = CreateClient();
        var credentials = new { email = $"{Guid.NewGuid():N}@example.com", password = "correct horse" };

        (await client.PostAsJsonAsync("/auth/register", credentials)).EnsureSuccessStatusCode();
        var login = await client.PostAsJsonAsync("/auth/login", credentials);
        login.EnsureSuccessStatusCode();
        var token = (await login.Content.ReadFromJsonAsync<AccessTokenResponse>())!.AccessToken;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return (client, credentials.email);
    }

    /// <summary>Reads or changes a table directly, for what the API does not show.</summary>
    public async Task<TResult> WithTableAsync<TEntity, TResult>(Func<IRepository<TEntity>, Task<TResult>> action)
        where TEntity : class
    {
        using var scope = Services.CreateScope();

        return await action(scope.ServiceProvider.GetRequiredService<IRepository<TEntity>>());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _database.GetConnectionString());

        // Tests run the reminder job themselves, at times of their choosing.
        builder.UseSetting("Reminders:Enabled", "false");
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient<OpenFoodFactsClient>().ConfigurePrimaryHttpMessageHandler(() => OpenFoodFacts);
            services.AddHttpClient<ExpoPushClient>().ConfigurePrimaryHttpMessageHandler(() => Expo);
        });
    }
}