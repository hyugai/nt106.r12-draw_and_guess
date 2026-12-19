using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using contracts.history;
using history.implementation;

namespace history;

public static class HistoryModule
{
    public static IServiceCollection AddHistoryModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<HistoryDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Database connection string is missing.");

            options.UseNpgsql(connectionString,
                postgres => postgres.MigrationsHistoryTable("__EFMigrationsHistory", "history"));
        });

        services.AddSingleton(
            Channel.CreateBounded<MatchCompletedEvent>(
                new BoundedChannelOptions(1024)
                {
                    SingleReader = true,
                    SingleWriter = false,
                    FullMode = BoundedChannelFullMode.Wait
                }));

        services.AddSingleton<
            IMatchEventPublisher,
            MatchEventPublisher>();

        services.AddHostedService<MatchWorker>();
        services.AddHostedService<HistoryMigrationService>();
        services.AddScoped<IHistoryService, HistoryService>();

        return services;
    }

    // Applies pending History migrations (schema "history").
    public static async Task MigrateHistoryDatabaseAsync(
        this IServiceProvider services,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
        await db.Database.MigrateAsync(ct);
    }
}
