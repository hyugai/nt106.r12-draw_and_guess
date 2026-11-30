using Microsoft.Extensions.DependencyInjection;

namespace draw_and_guess.history;

public static class HistoryModule
{
    public static IServiceCollection AddHistoryModule(
        this IServiceCollection services)
    {
        return services;
    }
}
