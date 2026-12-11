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
            entity.HasKey(match => match.Id).HasName("PK_matches");
            entity.Property(match => match.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(match => match.RoomId).HasColumnName("room_id");
            entity.Property(match => match.CompletedAt).HasColumnName("completed_at");
            entity.HasIndex(match => match.CompletedAt);

            entity.HasMany(match => match.Players)
                .WithOne(player => player.Match)
                .HasForeignKey(player => player.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MatchPlayer>(entity =>
        {
            entity.ToTable("match_players");
            entity.HasKey(player => new { player.MatchId, player.UserId });
            entity.Property(player => player.MatchId).HasColumnName("match_id");
            entity.Property(player => player.UserId).HasColumnName("user_id");
            entity.Property(player => player.Username)
                .HasColumnName("username")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(player => player.FinalScore).HasColumnName("final_score");
            entity.HasIndex(player => player.UserId);
        });
    }
}
