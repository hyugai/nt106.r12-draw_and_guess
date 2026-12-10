using System.Threading.Channels;
using contracts.history;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace history.implementation;

internal sealed class MatchWorker(
    Channel<MatchCompletedEvent> channel,
    ILogger<MatchWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await foreach (var match in
            channel.Reader.ReadAllAsync(stoppingToken))
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation(
                    "Received completed match: {MatchId}",
                    match.MatchId);
            }

            // Database persistence will be implemented later.
        }
    }
}
