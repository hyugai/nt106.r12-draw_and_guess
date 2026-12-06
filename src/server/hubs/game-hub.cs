using Microsoft.AspNetCore.SignalR;

namespace server.hubs;

public sealed class GameHub : Hub
{
    public string Ping()
    {
        return "Pong";
    }
}
