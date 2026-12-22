using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Npgsql;
using server.configuration;
using server.endpoints;
using server.hubs;
using server.notifications;
using contracts.gameplay;
using auth;
using rooms;
using gameplay;
using history;

var builder = WebApplication.CreateBuilder(args);

// Honor PaaS dynamic PORT (e.g., Render injects PORT=10000).
var portEnv = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portEnv) && int.TryParse(portEnv, out var port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Normalize postgres:// or postgresql:// URIs (e.g., Render DATABASE_URL) before module DI.
DatabaseConnection.Configure(builder.Configuration);

// Forwarded headers behind TLS-terminating reverse proxies (e.g., Render).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Rate limit auth endpoints per client IP to deter brute-force / spam.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        if (!context.Request.Path.StartsWithSegments("/api/auth"))
            return RateLimitPartition.GetNoLimiter("default");

        var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            key,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
});

// transport
builder.Services.AddSignalR(options => options.AddFilter<HubErrorFilter>());
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IGameNotifier, SignalRGameNotifier>();

// modules
builder.Services.AddAuthModule();
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule(builder.Configuration);

var app = builder.Build();

// Fail fast outside Development when JWT configuration is missing or weak,
// while allowing anonymous Development/test hosts (e.g., /health) to start.
if (!app.Environment.IsDevelopment())
{
    _ = app.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
}

app.UseForwardedHeaders();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHistoryEndpoints();
app.MapSiteEndpoints();

// liveness health check
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTimeOffset.UtcNow
}));

// readiness health check (does not expose connection details)
app.MapGet("/health/ready", async (
    IConfiguration config,
    CancellationToken ct) =>
{
    var connectionString = config.GetConnectionString("Default");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        return Results.Json(
            new { Status = "Unhealthy", Database = "Unconfigured" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    try
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(5));

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(timeoutCts.Token);

        await using var command = new NpgsqlCommand("SELECT 1", connection);
        await command.ExecuteScalarAsync(timeoutCts.Token);

        return Results.Ok(new { Status = "Ready", Database = "Connected" });
    }
    catch
    {
        return Results.Json(
            new { Status = "Unhealthy", Database = "Unavailable" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

// database health check (development diagnostic only)
if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (
        IConfiguration config,
        CancellationToken ct) =>
    {
        var connectionString =
            config.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Results.Problem(
                "Connection string is missing.");
        }

        var settings = new NpgsqlConnectionStringBuilder(
            connectionString);

        // Debug configuration without exposing credentials
        Console.WriteLine($"Host: {settings.Host}");
        Console.WriteLine($"Database: {settings.Database}");
        Console.WriteLine($"Username: {settings.Username}");
        Console.WriteLine(
            $"Password provided: {!string.IsNullOrEmpty(settings.Password)}");

        if (string.IsNullOrEmpty(settings.Password))
        {
            return Results.Problem(
                "Database password is missing.");
        }

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(ct);

        await using var command =
            new NpgsqlCommand("SELECT 1", connection);

        var result = await command.ExecuteScalarAsync(ct);

        return Results.Ok(new
        {
            Database = "Connected",
            Result = result
        });
    });
}

// auth: register, login, Google sign-in under /api/auth
app.MapAuthEndpoints();

// game hub
app.MapHub<GameHub>("/hubs/game", options => options.CloseOnAuthenticationExpiration = true);

//
app.Run();

public partial class Program { }
