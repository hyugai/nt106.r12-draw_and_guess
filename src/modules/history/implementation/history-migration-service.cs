using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace history.implementation;

// Runs History migrations at startup only when
// Database:MigrateOnStartup = true (env: Database__MigrateOnStartup=true).
// Disabled by default so tests and hosts without a database still start.
internal sealed class HistoryMigrationService(
    IServiceProvider services,
    IConfiguration configuration,
    ILogger<HistoryMigrationService> logger
) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Database:MigrateOnStartup"))
            return;

        logger.LogInformation("Applying history database migrations.");
        await services.MigrateHistoryDatabaseAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
