using System.Threading.Channels;
using contracts.history;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace history.implementation;

internal sealed class MatchWorker(
    Channel<MatchCompletedEvent> channel,
    IServiceScopeFactory scopeFactory,
    ILogger<MatchWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await foreach (var match in
            channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await PersistWithRetryAsync(match, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to persist match {MatchId}", match.MatchId);
            }
        }
    }

    private async Task PersistWithRetryAsync(MatchCompletedEvent match, CancellationToken ct)
    {
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await PersistMatchAsync(match, ct);
                return;
            }
            catch (Exception exception) when (attempt < maxAttempts && IsTransient(exception))
            {
                logger.LogWarning(exception,
                    "Match {MatchId} persistence failed on attempt {Attempt}; retrying",
                    match.MatchId, attempt);
                await Task.Delay(TimeSpan.FromSeconds(attempt * 2), ct);
            }
        }
    }

    private async Task PersistMatchAsync(MatchCompletedEvent match, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();

        if (await db.Matches.AnyAsync(saved => saved.Id == match.MatchId, ct))
        {
            return;
        }

        db.Matches.Add(new Match
        {
            Id = match.MatchId,
            RoomId = match.RoomId,
            CompletedAt = match.CompletedAt.ToUniversalTime(),
            Players = match.Players.Select(player => new MatchPlayer
            {
                MatchId = match.MatchId,
                UserId = player.UserId,
                Username = player.Username,
                FinalScore = player.FinalScore
            }).ToList()
        });

        try
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Persisted match {MatchId}", match.MatchId);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "PK_matches"
        })
        {
            logger.LogInformation("Duplicate match ignored: {MatchId}", match.MatchId);
        }
    }

    private static bool IsTransient(Exception exception) => exception switch
    {
        NpgsqlException postgres => postgres.IsTransient,
        TimeoutException => true,
        // EF can wrap a transient provider exception when executing a query or saving changes.
        DbUpdateException or InvalidOperationException when exception.InnerException is { } cause
            => IsTransient(cause),
        _ => false
    };
}
