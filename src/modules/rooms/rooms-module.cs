using contracts.rooms;
using Microsoft.Extensions.DependencyInjection;
using rooms.implementation;

namespace rooms;

public static class RoomsModule
{
    public static IServiceCollection AddRoomsModule(this IServiceCollection services)
    {
        services.AddSingleton<IRoomService, RoomManager>();
        return services;
    }
}