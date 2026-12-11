using System.Security.Claims;
using System.Threading.RateLimiting;
using Fridgely.Api.Data;
using Fridgely.Api.Data.Repositories;
using Fridgely.Api.Families;
using Fridgely.Api.Inventory;
using Fridgely.Api.Products;
using Fridgely.Api.Reminders;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>(tags: ["ready"]);

builder.Services.AddIdentityApiEndpoints<User>(options =>
    {
        options.User.RequireUniqueEmail = true;

        // Length over character rules: easier to type on a phone.
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorization();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

builder.Services.AddHttpClient<OpenFoodFactsClient>(client =>
{
    client.BaseAddress = new Uri("https://world.openfoodfacts.org/");

    // Open Food Facts asks every app to name itself.
    client.DefaultRequestHeaders.UserAgent.ParseAdd(
        builder.Configuration["OpenFoodFacts:UserAgent"] ?? "Fridgely/0.1");

    // Shorter than the app's own timeout, so the app gets our explanation.
    client.Timeout = TimeSpan.FromSeconds(8);
});
builder.Services.AddScoped<ProductCatalog>();
builder.Services.AddReminders(builder.Configuration);

// The browser preview of the app is served from another port.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options => options.AddDefaultPolicy(
        policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
}

// Keeps invite codes from being guessed.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(FamilyEndpoints.JoinRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
        context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors();
}
else
{
    // Phones reach the development server over plain HTTP.
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGroup("/auth").MapIdentityApi<User>();
app.MapFamilyEndpoints();
app.MapProductEndpoints();
app.MapInventoryEndpoints();
app.MapDeviceEndpoints();

// /health: the API is running. /health/ready: it can also reach the database.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.Run();