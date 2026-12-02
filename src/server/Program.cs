using Microsoft.Data.SqlClient;
using draw_and_guess.server.hubs;
using draw_and_guess.auth;
using draw_and_guess.rooms;
using draw_and_guess.gameplay;
using draw_and_guess.history;

using draw_and_guess.contracts.history;

var builder = WebApplication.CreateBuilder(args);

// transport
builder.Services.AddSignalR();
builder.Services.AddAuthorization();

// modules
builder.Services.AddAuthModule();
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule();

var app = builder.Build();

// application health
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTimeOffset.UtcNow
}));

// database health
if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (IConfiguration config) =>
    {
        var connectionString = config
            .GetConnectionString("Default");

        var builder = new SqlConnectionStringBuilder(
            connectionString)
        {
            InitialCatalog = "master"
        };

        await using var connection =
            new SqlConnection(builder.ConnectionString);

        await connection.OpenAsync();

        await using var command =
            new SqlCommand("SELECT 1", connection);

        var result = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            Database = "Connected",
            Result = result
        });
    });
}

// test event communication
if (app.Environment.IsDevelopment())
{
    app.MapPost("/debug/match",
        async (IMatchEventPublisher publisher) =>
        {
            var match = new MatchCompletedEvent(
                Guid.NewGuid(),
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                new[]
                {
                    new MatchPlayerResult(
                        Guid.NewGuid(),
                        "player01",
                        100)
                });

            await publisher.PublishAsync(match);

            return Results.Accepted();
        });
}

app.MapHub<GameHub>("/hubs/game");

app.Run();

public partial class Program { }
