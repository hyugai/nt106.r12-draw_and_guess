using Microsoft.AspNetCore.SignalR;

namespace draw_and_guess.server.hubs;

public sealed class GameHub : Hub
{
    public string Ping()
    {
        return "Pong";
    }
}
