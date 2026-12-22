using Microsoft.EntityFrameworkCore;

namespace auth.implementation;

internal sealed class AuthDbContext(DbContextOptions<AuthDbContext> options)
    : DbContext(options)
{
    public const string Schema = "auth";

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(u => u.Id);

            user.Property(u => u.Id).HasColumnName("id");

            user.Property(u => u.Username)
                .HasColumnName("username")
                .HasMaxLength(AuthValidator.MaxUsernameLength)
                .IsRequired();

            user.Property(u => u.NormalizedUsername)
                .HasColumnName("normalized_username")
                .HasMaxLength(AuthValidator.MaxUsernameLength)
                .IsRequired();

            user.HasIndex(u => u.NormalizedUsername).IsUnique();

            user.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired();

            user.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(AuthValidator.MaxEmailLength);

            user.Property(u => u.GoogleSubject)
                .HasColumnName("google_subject")
                .HasMaxLength(255);

            user.HasIndex(u => u.GoogleSubject).IsUnique();

            user.Property(u => u.CreatedAt).HasColumnName("created_at");
            user.Property(u => u.LastLoginAt).HasColumnName("last_login_at");
        });
    }
}
