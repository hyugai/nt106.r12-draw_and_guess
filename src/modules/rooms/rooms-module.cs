using Microsoft.Extensions.DependencyInjection;

namespace draw_and_guess.rooms;

public static class RoomsModule
{
    public static IServiceCollection AddRoomsModule(
        this IServiceCollection services)
    {
        return services;
    }
}
