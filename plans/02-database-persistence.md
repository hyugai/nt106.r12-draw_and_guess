# Phase 2 — Database persistence

## Step 4. Prepare the directory

The checkout has the History module, bounded event channel, publisher, and logging worker. The entities, DbContext, and generated migrations are pending. Phase 4 adds the query service.

The directory will have this layout after Phase 4.

```text
src/modules/history/
├── implementation/
│   ├── match.cs
│   ├── match-player.cs
│   ├── history-db-context.cs
│   ├── history-service.cs
│   ├── match-event-publisher.cs
│   └── match-worker.cs
├── migrations/
├── history-module.cs
└── history.csproj
```
Use the existing `history.implementation` and `contracts.history` namespaces.

## Step 5. Design the schema

```mermaid
erDiagram
  matches ||--o{ match_players : contains
  matches {
    uuid id PK
    uuid room_id
    timestamptz completed_at
  }
  match_players {
    uuid match_id PK,FK
    uuid user_id PK
    varchar username
    int final_score
  }
```
Gameplay supplies MatchId and scores; Auth supplies UserId. Username is a historical snapshot. MatchId is the idempotency key. No foreign key to Auth's users table.

## Step 6. Create `implementation/match.cs`

```csharp
namespace history.implementation;
internal sealed class Match
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public DateTimeOffset CompletedAt { get; set; }
    public List<MatchPlayer> Players { get; set; } = [];
}
```

## Step 7. Create `implementation/match-player.cs`

```csharp
namespace history.implementation;
internal sealed class MatchPlayer
{
    public Guid MatchId { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int FinalScore { get; set; }
    public Match Match { get; set; } = null!;
}
```

## Step 8. Create `implementation/history-db-context.cs`

```csharp
using Microsoft.EntityFrameworkCore;
namespace history.implementation;
internal sealed class HistoryDbContext(
    DbContextOptions<HistoryDbContext> options) : DbContext(options)
{
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchPlayer> MatchPlayers => Set<MatchPlayer>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("history");
        modelBuilder.Entity<Match>(entity =>
        {
            entity.ToTable("matches");
            entity.HasKey(x => x.Id).HasName("PK_matches");
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.RoomId).HasColumnName("room_id");
            entity.Property(x => x.CompletedAt).HasColumnName("completed_at");
            entity.HasIndex(x => x.CompletedAt);
            entity.HasMany(x => x.Players).WithOne(x => x.Match)
                .HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<MatchPlayer>(entity =>
        {
            entity.ToTable("match_players");
            entity.HasKey(x => new { x.MatchId, x.UserId });
            entity.Property(x => x.MatchId).HasColumnName("match_id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.Username).HasColumnName("username").HasMaxLength(100).IsRequired();
            entity.Property(x => x.FinalScore).HasColumnName("final_score");
            entity.HasIndex(x => x.UserId);
        });
    }
}
```
Store timestamps in UTC. The schema separates ownership; composite keys prevent duplicate players and indexes support lookups.

## Step 9. Register HistoryDbContext

Extend the existing registration in `src/modules/history/history-module.cs` to accept configuration and register the DbContext.

```csharp
using System.Threading.Channels;
using contracts.history;
using history.implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace history;
public static class HistoryModule
{
    public static IServiceCollection AddHistoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Database connection string is missing.");
        services.AddDbContext<HistoryDbContext>(options => options.UseNpgsql(connectionString,
            pg => pg.MigrationsHistoryTable("__EFMigrationsHistory", "history")));
        services.AddSingleton(Channel.CreateBounded<MatchCompletedEvent>(new BoundedChannelOptions(1024)
        { SingleReader = true, SingleWriter = false, FullMode = BoundedChannelFullMode.Wait }));
        services.AddSingleton<IMatchEventPublisher, MatchEventPublisher>();
        services.AddHostedService<MatchWorker>();
        return services;
    }
}
```
Update the existing parameterless call in `src/server/Program.cs` to `builder.Services.AddHistoryModule(builder.Configuration);`. Run `dotnet build`.

## Step 10. Create initial migration

For a trusted, shell-compatible `.env` only:
```bash
set -a
source .env
set +a
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};"
dotnet ef dbcontext list --project src/modules/history/history.csproj --startup-project src/server/server.csproj
dotnet ef migrations add InitialHistory \
    --project src/modules/history/history.csproj \
    --startup-project src/server/server.csproj \
    --context HistoryDbContext --output-dir migrations
```
Ensure startup project references compatible Microsoft.EntityFrameworkCore.Design. Review the generated migration and model snapshot.

## Step 11. Apply migration

```bash
docker compose up -d postgres
dotnet ef database update --project src/modules/history/history.csproj \
    --startup-project src/server/server.csproj --context HistoryDbContext
docker compose exec postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'
```
```sql
\dt history.*
\d history.matches
\d history.match_players
```
Expected: matches, match_players, __EFMigrationsHistory. Apply migrations once before multi-server deployment, not independently on each instance.
