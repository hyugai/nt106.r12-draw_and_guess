# phase-7
## step-19
```bash
cat > "src/modules/history/implementation/match-event-publisher.cs" <<EOF
using System.Threading.Channels;
using draw_and_guess.contracts.history;

namespace draw_and_guess.history.implementation;

implementation sealed class MatchEventPublisher(
    Channel<MatchCompletedEvent> channel
) : IMatchEventPublisher
{
    public ValueTask PublishAsync(
        MatchCompletedEvent match,
        CancellationToken ct = default)
    {
        return channel.Writer.WriteAsync(match, ct);
    }
}
EOF
```

```bash
cat > "src/modules/history/implementation/match-worker.cs" <<EOF
using System.Threading.Channels;
using draw_and_guess.contracts.history;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace draw_and_guess.history.implementation;

implementation sealed class MatchWorker(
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
EOF
```

```bash
cat > "src/modules/history/history-module.cs" <<EOF
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using draw_and_guess.contracts.history;
using draw_and_guess.history.implementation;

namespace draw_and_guess.history;

public static class HistoryModule
{
    public static IServiceCollection AddHistoryModule(
        this IServiceCollection services)
    {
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

        return services;
    }
}
EOF
```
