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
