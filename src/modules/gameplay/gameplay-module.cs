using Microsoft.Extensions.DependencyInjection;

namespace gameplay;

public static class GameplayModule
{
    public static IServiceCollection AddGameplayModule(
        this IServiceCollection services)
    {
        return services;
    }
}
