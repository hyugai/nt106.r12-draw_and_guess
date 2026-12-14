using contracts.gameplay;
using gameplay.implementation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace gameplay;

public static class GameplayModule
{
    public static IServiceCollection AddGameplayModule(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IGameSynchronizer, GameSynchronizer>();
        services.TryAddSingleton<IRoundTimer, RoundTimer>();
        services.TryAddSingleton<IGameService, GameService>();
        return services;
    }
}
