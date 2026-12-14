using System.Data.Common;
using contracts.history;
using history.implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace history.tests;

[Collection(HistoryDatabaseCollection.Name)]
public sealed class MatchWorkerTests(HistoryDatabase database)
{
    [HistoryDatabaseFact]
    public async Task Worker_PersistsMatchAndAllPlayerScoresInUtc()
    {
        var winner = new MatchPlayerResult(Guid.NewGuid(), "winner", 250);
        var runnerUp = new MatchPlayerResult(Guid.NewGuid(), "runner_up", 150);
        var match = CreateEvent(winner, runnerUp) with
        {
            CompletedAt = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.FromHours(7))
        };

        await PublishAndVerifyAsync([match], async db =>
        {
            var saved = await ReadMatchAsync(db, match.MatchId);
            Assert.Equal(match.RoomId, saved.RoomId);
            Assert.Equal(match.CompletedAt.ToUniversalTime(), saved.CompletedAt);
            Assert.Equal(TimeSpan.Zero, saved.CompletedAt.Offset);
            Assert.Equal(2, saved.Players.Count);
            Assert.Contains(saved.Players, player => player.UserId == winner.UserId
                && player.Username == winner.Username && player.FinalScore == winner.FinalScore);
            Assert.Contains(saved.Players, player => player.UserId == runnerUp.UserId
                && player.Username == runnerUp.Username && player.FinalScore == runnerUp.FinalScore);
        });
    }

    [HistoryDatabaseFact]
    public async Task Worker_DuplicateMatchPreservesOriginalPlayers()
    {
        var player = new MatchPlayerResult(Guid.NewGuid(), "original", 200);
        var match = CreateEvent(player);
        var duplicate = match with { Players = [player with { Username = "duplicate", FinalScore = 900 }] };

        await PublishAndVerifyAsync([match, duplicate, CreateEvent()], async db =>
        {
            var saved = await ReadMatchAsync(db, match.MatchId);
            var savedPlayer = Assert.Single(saved.Players);
            Assert.Equal(player.UserId, savedPlayer.UserId);
            Assert.Equal(player.Username, savedPlayer.Username);
            Assert.Equal(player.FinalScore, savedPlayer.FinalScore);
        });
    }

    [HistoryDatabaseFact]
    public async Task Worker_RollsBackFailedMatchAndPersistsNextMatch()
    {
        var invalid = CreateEvent(
            new MatchPlayerResult(Guid.NewGuid(), "valid_player", 200),
            new MatchPlayerResult(Guid.NewGuid(), new string('x', 101), 100));
        var next = CreateEvent(new MatchPlayerResult(Guid.NewGuid(), "next_player", 150));

        await PublishAndVerifyAsync([invalid, next], async db =>
        {
            Assert.False(await db.Matches.AnyAsync(match => match.Id == invalid.MatchId));
            Assert.False(await db.MatchPlayers.AnyAsync(player => player.MatchId == invalid.MatchId));
            Assert.Equal(150, Assert.Single((await ReadMatchAsync(db, next.MatchId)).Players).FinalScore);
        });
    }

    [HistoryDatabaseFact]
    public async Task Worker_StopsAfterThreeTransientFailuresAndContinues()
    {
        var unavailable = CreateEvent();
        var next = CreateEvent(new MatchPlayerResult(Guid.NewGuid(), "next_player", 150));
        var failure = new TimeoutForMatchQuery(unavailable.MatchId);

        await PublishAndVerifyAsync([unavailable, next], async db =>
        {
            Assert.Equal(3, failure.Attempts);
            Assert.False(await db.Matches.AnyAsync(match => match.Id == unavailable.MatchId));
            Assert.Equal(150, Assert.Single((await ReadMatchAsync(db, next.MatchId)).Players).FinalScore);
        }, failure);
    }

    private async Task PublishAndVerifyAsync(
        MatchCompletedEvent[] matches,
        Func<HistoryDbContext, Task> verify,
        DbCommandInterceptor? interceptor = null)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["ConnectionStrings:Default"] = HistoryDatabase.ConnectionString;
        builder.Services.AddHistoryModule(builder.Configuration);
        if (interceptor is not null)
        {
            builder.Services.ConfigureDbContext<HistoryDbContext>(options => options.AddInterceptors(interceptor));
        }

        using var host = builder.Build();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            await host.StartAsync(timeout.Token);
            var publisher = host.Services.GetRequiredService<IMatchEventPublisher>();
            foreach (var match in matches)
            {
                await publisher.PublishAsync(match, timeout.Token);
            }

            // The channel has a single reader, so the final event is a completion signal.
            await using var scope = database.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
            var lastMatchId = matches[^1].MatchId;
            while (!await db.Matches.AnyAsync(match => match.Id == lastMatchId, timeout.Token))
            {
                await Task.Delay(TimeSpan.FromMilliseconds(100), timeout.Token);
            }

            await verify(db);
        }
        finally
        {
            try
            {
                await host.StopAsync();
            }
            finally
            {
                await database.DeleteMatchesAsync(matches.Select(match => match.MatchId).Distinct().ToArray());
            }
        }
    }

    private static MatchCompletedEvent CreateEvent(params MatchPlayerResult[] players) =>
        new(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow, players);

    private static Task<Match> ReadMatchAsync(HistoryDbContext db, Guid matchId) =>
        db.Matches.AsNoTracking()
            .Include(match => match.Players)
            .SingleAsync(match => match.Id == matchId);

    private sealed class TimeoutForMatchQuery(Guid matchId) : DbCommandInterceptor
    {
        private int attempts;

        public int Attempts => Volatile.Read(ref attempts);

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.CommandSource == CommandSource.LinqQuery
                && command.Parameters.Cast<DbParameter>().Any(parameter => Equals(parameter.Value, matchId)))
            {
                Interlocked.Increment(ref attempts);
                throw new NpgsqlException("Simulated database timeout.", new TimeoutException());
            }

            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }
    }
}
