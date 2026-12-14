# Phase 5 — Testing

## Step 21. Prepare test project

The solution already includes `tests/history.tests/history.tests.csproj` with a reference to the History module. Add the test files to that project.

```text
tests/history.tests/
├── match-event-publisher-tests.cs
├── match-worker-tests.cs
├── history-service-tests.cs
├── history-endpoint-tests.cs
└── history.tests.csproj
```

The History module references the shared `src/contracts/contracts.csproj`. Add this attribute in `src/modules/history/assembly-info.cs` to test internal History types.
```csharp
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("history.tests")]
```

## Step 22. Test publisher (no Docker required)

```csharp
using System.Threading.Channels;
using contracts.history;
using history.implementation;
using Xunit;
namespace history.tests;
public sealed class MatchEventPublisherTests
{
    [Fact]
    public async Task PublishAsync_ShouldEnqueueMatch()
    {
        var channel = Channel.CreateUnbounded<MatchCompletedEvent>();
        var publisher = new MatchEventPublisher(channel);
        var match = new MatchCompletedEvent(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow,
            [new MatchPlayerResult(Guid.NewGuid(), "player1", 100)]);
        await publisher.PublishAsync(match);
        Assert.True(channel.Reader.TryRead(out var received));
        Assert.NotNull(received);
        Assert.Equal(match.MatchId, received.MatchId);
        Assert.Equal(match.Players.ToArray(), received.Players.ToArray());
    }
}
```
Run `dotnet test tests/history.tests` (once integration tests exist, configure test DB first or filter unit tests).

## Step 23. Configure dedicated database

```bash
docker compose up -d postgres
docker compose exec postgres sh -c 'createdb -U "$POSTGRES_USER" draw_and_guess_test'
export HISTORY_TEST_CONNECTION_STRING="Host=localhost;Port=5432;Database=draw_and_guess_test;Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};"
```
Load trusted local environment variables first (see Phase 2). Do not run destructive tests against development data. Apply migrations, seed isolated records, and clean only records belonging to the test.

## Step 24. Test worker persistence

```csharp
using contracts.history;
using history;
using history.implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;
namespace history.tests;
public sealed class MatchWorkerTests
{
    [Fact]
    public async Task Worker_ShouldPersistCompletedMatch()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["ConnectionStrings:Default"] =
            Environment.GetEnvironmentVariable("HISTORY_TEST_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Test database is not configured.");
        builder.Services.AddHistoryModule(builder.Configuration);
        using var host = builder.Build();
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
            await db.Database.MigrateAsync();
        }
        var match = new MatchCompletedEvent(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow,
            [new MatchPlayerResult(Guid.NewGuid(), "test_player", 200)]);
        await host.StartAsync();
        try
        {
            var publisher = host.Services.GetRequiredService<IMatchEventPublisher>();
            await publisher.PublishAsync(match);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            while (!timeout.IsCancellationRequested)
            {
                await using var scope = host.Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
                var saved = await db.Matches.Include(m => m.Players)
                    .FirstOrDefaultAsync(m => m.Id == match.MatchId, timeout.Token);
                if (saved is not null)
                {
                    Assert.Single(saved.Players);
                    Assert.Equal(200, saved.Players[0].FinalScore);
                    return;
                }
                await Task.Delay(100, timeout.Token);
            }
            Assert.Fail("Match was not persisted.");
        }
        finally
        {
            await host.StopAsync();
            await using var scope = host.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
            await db.Matches.Where(m => m.Id == match.MatchId).ExecuteDeleteAsync();
        }
    }
}
```
Bounded polling handles asynchronous processing. Timeout cancellation can also fail the test. Add compatible hosting dependencies if necessary.

## Step 25. Test checklist

- [ ] HT-01 Publisher enqueues valid event (unit)
- [ ] HT-02 Defensive copy protects queued players (unit)
- [ ] HT-03 Worker saves match (integration)
- [ ] HT-04 All players and scores saved (integration)
- [ ] HT-05 Duplicate MatchId is ignored (integration)
- [ ] HT-06 Failed transaction leaves no partial records (integration)
- [ ] HT-07 Worker continues after a failed event (integration)
- [ ] HT-08 Transient failure triggers bounded retries (integration)
- [ ] HT-09 Query returns only requesting user's matches (integration)
- [ ] HT-10 Unrelated user cannot read details (integration)
- [ ] HT-11 Ordering and pagination correct (integration)
- [ ] HT-12 Unauthenticated API returns 401 (API)
- [ ] HT-13 Unknown or unauthorized match returns 404 (API)
- [ ] HT-14 Records survive restart (Docker)
- [ ] HT-15 Complete gameplay generates one stored match (E2E)

## Step 26. Final backend tests and commit

```bash
docker compose up -d postgres
dotnet build
dotnet test tests/history.tests
dotnet test
docker compose up -d --build
curl http://localhost:8080/health
curl http://localhost:8080/health/db
git add src/modules/history src/contracts/history src/server tests/history.tests
git commit -m "feat(history): implement asynchronous match persistence and history API"
git push origin feature/history
```
Review staged changes and ensure secrets are not committed. Tests require the configured isolated database for integration cases.
