using Npgsql;
using server.endpoints;
using server.hubs;
using server.notifications;
using contracts.gameplay;
using auth;
using rooms;
using gameplay;
using history;

var builder = WebApplication.CreateBuilder(args);

// transport
builder.Services.AddSignalR();
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IGameNotifier, SignalRGameNotifier>();

// modules
builder.Services.AddAuthModule();
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule(builder.Configuration);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapHistoryEndpoints();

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

// auth: POST /api/auth/register, POST /api/auth/login
app.MapAuthEndpoints();

// game hub
app.MapHub<GameHub>("/hubs/game", options => options.CloseOnAuthenticationExpiration = true);

//
app.Run();

public partial class Program { }
