using contracts.history;
using history.implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace history.tests;

public sealed class HistoryDatabaseFactAttribute : FactAttribute
{
    public HistoryDatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(HistoryDatabase.ConnectionString))
        {
            Skip = "Set HISTORY_TEST_CONNECTION_STRING to run against a dedicated PostgreSQL test database.";
        }
    }
}

[CollectionDefinition(HistoryDatabaseCollection.Name)]
public sealed class HistoryDatabaseCollection : ICollectionFixture<HistoryDatabase>
{
    public const string Name = "History database";
}

public sealed class HistoryDatabase : IAsyncLifetime
{
    private ServiceProvider? services;

    internal static string? ConnectionString =>
        Environment.GetEnvironmentVariable("HISTORY_TEST_CONNECTION_STRING");

    public async Task InitializeAsync()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            return;
        }

        var configuration = new ConfigurationManager
        {
            ["ConnectionStrings:Default"] = ConnectionString
        };
        services = new ServiceCollection()
            .AddHistoryModule(configuration)
            .BuildServiceProvider();

        await using var scope = CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync() => services?.DisposeAsync().AsTask() ?? Task.CompletedTask;

    internal AsyncServiceScope CreateScope() =>
        (services ?? throw new InvalidOperationException("History test database is not configured."))
        .CreateAsyncScope();

    internal async Task InsertMatchesAsync(params Match[] matches)
    {
        await using var scope = CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
        db.Matches.AddRange(matches);
        await db.SaveChangesAsync();
    }

    internal async Task DeleteMatchesAsync(params Guid[] matchIds)
    {
        await using var scope = CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
        await db.Matches.Where(match => matchIds.Contains(match.Id)).ExecuteDeleteAsync();
    }

    internal static Match CreateMatch(DateTimeOffset completedAt, params MatchPlayerResult[] players) =>
        new()
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            CompletedAt = completedAt,
            Players = players.Select(player => new MatchPlayer
            {
                UserId = player.UserId,
                Username = player.Username,
                FinalScore = player.FinalScore
            }).ToList()
        };
}
