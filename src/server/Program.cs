using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Npgsql;
using server.endpoints;
using server.hubs;
using auth;
using rooms;
using gameplay;
using history;

var builder = WebApplication.CreateBuilder(args);

// transport
builder.Services.AddSignalR();

// authentication: validate JWTs issued by the Auth module (same Jwt options)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
    {
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters =
            jwt.Value.CreateValidationParameters();

        // Browsers/WebSockets cannot send an Authorization header to the hub,
        // so SignalR passes the token as ?access_token=...
        bearer.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];

                if (!string.IsNullOrEmpty(token) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// modules
builder.Services.AddAuthModule(builder.Configuration);
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule();

var app = builder.Build();

// apply module migrations when explicitly enabled (e.g. in Docker Compose)
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.MigrateAuthDatabaseAsync();
}

app.UseAuthentication();
app.UseAuthorization();

// auth endpoints
app.MapAuthEndpoints();

// application health check
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTimeOffset.UtcNow
}));

// database health check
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

// game hub
app.MapHub<GameHub>("/hubs/game")
    .RequireAuthorization();

//
app.Run();

//public partial class Program { }
