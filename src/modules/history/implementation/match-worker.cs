using System.Threading.Channels;
using draw_and_guess.contracts.history;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace draw_and_guess.history.implementation;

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
            logger.LogInformation(
                "Received completed match: {MatchId}",
                match.MatchId);

            // Database persistence will be implemented later.
        }
    }
}
