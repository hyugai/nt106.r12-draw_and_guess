using Microsoft.Extensions.DependencyInjection;

namespace draw_and_guess.gameplay;

public static class GameplayModule
{
    public static IServiceCollection AddGameplayModule(
        this IServiceCollection services)
    {
        return services;
    }
}
