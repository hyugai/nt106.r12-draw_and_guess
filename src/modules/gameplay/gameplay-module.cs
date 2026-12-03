using System.Runtime.CompilerServices;
using draw_and_guess.gameplay.implementation;
using drawandguess.contracts.gameplay;
using Microsoft.Extensions.DependencyInjection;

[assembly: InternalsVisibleTo("gameplay.tests")]

namespace draw_and_guess.gameplay;

public static class GameplayModule
{
    public static IServiceCollection AddGameplayModule(
        this IServiceCollection services)
    {
        services.AddSingleton<IGameService, GameService>();
        return services;
    }
}
