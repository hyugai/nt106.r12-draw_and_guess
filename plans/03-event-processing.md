# Phase 3 — Asynchronous event processing

## Step 12. Verify event contracts

The existing `src/contracts/history/match-completed-event.cs` contains all three contracts.
```csharp
namespace contracts.history;
public sealed record MatchCompletedEvent(Guid MatchId, Guid RoomId,
    DateTimeOffset CompletedAt, IReadOnlyList<MatchPlayerResult> Players);
public sealed record MatchPlayerResult(Guid UserId, string Username, int FinalScore);
public interface IMatchEventPublisher
{
    ValueTask PublishAsync(MatchCompletedEvent match, CancellationToken ct = default);
}
```

## Step 13. Add a defensive copy in `match-event-publisher.cs`

The current publisher enqueues the supplied event directly. Update it to snapshot the player list before enqueueing.

```csharp
using System.Threading.Channels;
using contracts.history;
namespace history.implementation;
internal sealed class MatchEventPublisher(Channel<MatchCompletedEvent> channel) : IMatchEventPublisher
{
    public ValueTask PublishAsync(MatchCompletedEvent match, CancellationToken ct = default)
    {
        var snapshot = match with { Players = Array.AsReadOnly(match.Players.ToArray()) };
        return channel.Writer.WriteAsync(snapshot, ct);
    }
}
```
Defensive copying protects the snapshot. A full bounded channel waits; publishing does not wait for persistence under normal load.

```mermaid
flowchart TD
    A[Gameplay] --> B[IMatchEventPublisher]
    B --> C[Channel]
    C --> D[MatchWorker]
    D --> E[PostgreSQL]
```

## Step 14. Implement worker persistence

The existing worker logs each completed match. After Phase 2 creates the DbContext, update `src/modules/history/implementation/match-worker.cs` to persist it.
```csharp
using System.Threading.Channels;
using contracts.history;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
namespace history.implementation;
internal sealed class MatchWorker(Channel<MatchCompletedEvent> channel,
    IServiceScopeFactory scopeFactory, ILogger<MatchWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var match in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await PersistWithRetryAsync(match, stoppingToken);
                logger.LogInformation("Processed match: {MatchId}", match.MatchId);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            { logger.LogError(ex, "Failed to persist match: {MatchId}", match.MatchId); }
        }
    }
    private async Task PersistMatchAsync(MatchCompletedEvent match, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
        if (await db.Matches.AnyAsync(x => x.Id == match.MatchId, ct)) return;
        db.Matches.Add(new Match
        {
            Id = match.MatchId, RoomId = match.RoomId,
            CompletedAt = match.CompletedAt.ToUniversalTime(),
            Players = match.Players.Select(p => new MatchPlayer
            { MatchId = match.MatchId, UserId = p.UserId, Username = p.Username, FinalScore = p.FinalScore }).ToList()
        });
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "PK_matches" })
        { logger.LogInformation("Duplicate match ignored: {MatchId}", match.MatchId); }
    }
    // Step 15: bounded retries
    private async Task PersistWithRetryAsync(MatchCompletedEvent match, CancellationToken ct)
    {
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try { await PersistMatchAsync(match, ct); return; }
            catch (Exception ex) when (attempt < maxAttempts && IsTransient(ex))
            {
                logger.LogWarning(ex, "Retry {Attempt} for match {MatchId}", attempt, match.MatchId);
                await Task.Delay(TimeSpan.FromSeconds(attempt * 2), ct);
            }
        }
    }
    private static bool IsTransient(Exception ex) => ex switch
    {
        NpgsqlException pg => pg.IsTransient,
        DbUpdateException { InnerException: NpgsqlException pg } => pg.IsTransient,
        TimeoutException => true,
        _ => false
    };
}
```
The singleton worker creates a scoped DbContext per attempt. A single SaveChanges operation persists the match and player rows together. Verify the primary-key constraint name in the migration.

## Step 15. Retry handling

The worker above includes three attempts with 2-second and 4-second delays. Non-transient failures are logged. In-memory events may be lost on crash, shutdown or exhausted retries; durable queues/outbox are future enhancements.

## Step 16. Manual pipeline test

Temporary development-only endpoint before `app.Run()` (import `contracts.history`):
```csharp
if (app.Environment.IsDevelopment())
{
    app.MapPost("/debug/match", async (IMatchEventPublisher publisher, CancellationToken ct) =>
    {
        var match = new MatchCompletedEvent(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow,
            [new MatchPlayerResult(Guid.NewGuid(), "player1", 250),
             new MatchPlayerResult(Guid.NewGuid(), "player2", 150)]);
        await publisher.PublishAsync(match, ct);
        return Results.Accepted(value: new { match.MatchId, Status = "Queued" });
    });
}
```
```bash
docker compose up -d --build
curl -X POST http://localhost:8080/debug/match
docker compose logs --tail=50 server
```
```sql
SELECT * FROM history.matches;
SELECT * FROM history.match_players;
```
Expected: one match and two players, scores 250 and 150. Remove debug endpoint after testing.
