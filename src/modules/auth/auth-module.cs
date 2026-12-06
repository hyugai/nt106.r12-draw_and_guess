using auth.implementation;
using contracts.auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace auth;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                o => System.Text.Encoding.UTF8.GetByteCount(o.Key) >= JwtOptions.MinKeyBytes,
                $"Jwt:Key must be at least {JwtOptions.MinKeyBytes} bytes.")
            .ValidateOnStart();

        // Resolved lazily, so the server can start (e.g. /health) even when
        // the connection string is supplied later by a test factory.
        services.AddDbContext<AuthDbContext>((sp, options) =>
        {
            var connectionString =
                sp.GetRequiredService<IConfiguration>().GetConnectionString("Default")
                ?? throw new InvalidOperationException(
                    "Connection string 'Default' is missing.");

            options.UseNpgsql(connectionString, ConfigureNpgsql);
        });

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton<JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }

    // Applies pending Auth migrations (schema "auth").
    public static async Task MigrateAuthDatabaseAsync(
        this IServiceProvider services,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await db.Database.MigrateAsync(ct);
    }

    internal static void ConfigureNpgsql(NpgsqlDbContextOptionsBuilder npgsql) =>
        // Separate history table so Auth and History migrations never collide.
        npgsql.MigrationsHistoryTable(
            "__EFMigrationsHistory", AuthDbContext.Schema);
}
