# phase-1
## step-1
```bash
touch src/modules/history/implementation/{match,match-player,history-db-context,history-service}.cs
```

```bash
cat << 'EOF' > src/modules/history/implementation/match.cs
namespace history.implementation;

internal sealed class Match
{
    public Guid Id { get; set; }

    public Guid RoomId { get; set; }

    public DateTimeOffset CompletedAt { get; set; }

    public List<MatchPlayer> Players { get; set; } = [];
}
EOF
```

```bash
cat << 'EOF' > src/modules/history/implementation/match-player.cs
namespace history.implementation;

internal sealed class MatchPlayer
{
    public Guid MatchId { get; set; }

    public Guid UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public int FinalScore { get; set; }

    public Match Match { get; set; } = null!;
}
EOF
```

```bash
cat << 'EOF' > src/modules/history/implementation/history-db-context.cs
using Microsoft.EntityFrameworkCore;

namespace history.implementation;

internal sealed class HistoryDbContext(
    DbContextOptions<HistoryDbContext> options
) : DbContext(options)
{
    public DbSet<Match> Matches => Set<Match>();

    public DbSet<MatchPlayer> MatchPlayers => Set<MatchPlayer>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("history");

        modelBuilder.Entity<Match>(entity =>
        {
            entity.ToTable("matches");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            entity.Property(x => x.RoomId)
                .HasColumnName("room_id");

            entity.Property(x => x.CompletedAt)
                .HasColumnName("completed_at");

            entity.HasIndex(x => x.CompletedAt);

            entity.HasMany(x => x.Players)
                .WithOne(x => x.Match)
                .HasForeignKey(x => x.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MatchPlayer>(entity =>
        {
            entity.ToTable("match_players");

            entity.HasKey(x => new
            {
                x.MatchId,
                x.UserId
            });

            entity.Property(x => x.MatchId)
                .HasColumnName("match_id");

            entity.Property(x => x.UserId)
                .HasColumnName("user_id");

            entity.Property(x => x.Username)
                .HasColumnName("username")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.FinalScore)
                .HasColumnName("final_score");

            entity.HasIndex(x => x.UserId);
        });
    }
}
EOF
```

```bash
cat << 'EOF' > src/modules/history/history-module.cs
using System.Threading.Channels;
using contracts.history;
using history.implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace history;

public static class HistoryModule
{
    public static IServiceCollection AddHistoryModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        // Database
        services.AddDbContext<HistoryDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                pg => pg.MigrationsHistoryTable(
                    "__EFMigrationsHistory", "history")));

        // Event channel
        services.AddSingleton(
            Channel.CreateBounded<MatchCompletedEvent>(
                new BoundedChannelOptions(1024)
                {
                    SingleReader = true,
                    SingleWriter = false,
                    FullMode = BoundedChannelFullMode.Wait
                }));

        // Event publisher
        services.AddSingleton<
            IMatchEventPublisher,
            MatchEventPublisher>();

        // Background worker
        services.AddHostedService<MatchWorker>();

        return services;
    }
}
EOF
```

```bash
OLD='builder.Services.AddHistoryModule()'
NEW=$'builder.Services.AddHistoryModule(\n    builder.Configuration);'

awk -v old="$OLD" -v new="$NEW" '
  i = index($0, old) {
    $0 = substr($0, 1, i - 1) new substr($0, i + length(old))
  }
  1
' Program.cs > tmp && mv tmp Program.cs
```
