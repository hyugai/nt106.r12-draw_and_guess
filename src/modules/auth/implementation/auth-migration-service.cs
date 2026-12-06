using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace auth.implementation;

// Runs the Auth migrations at startup only when
// Database:MigrateOnStartup = true (env: Database__MigrateOnStartup=true).
// Disabled by default so tests and hosts without a database still start.
internal sealed class AuthMigrationService(
    IServiceProvider services,
    IConfiguration configuration,
    ILogger<AuthMigrationService> logger
) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Database:MigrateOnStartup"))
            return;

        logger.LogInformation("Applying auth database migrations.");
        await services.MigrateAuthDatabaseAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
