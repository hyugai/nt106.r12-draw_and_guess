using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.SignalR;
using server.hubs;

namespace server.notifications;

public sealed class SignalRGameNotifier
{
    private readonly IHubContext<GameHub> _hubContext;
    private readonly IRoomService _roomService;

    public SignalRGameNotifier(IHubContext<GameHub> hubContext, IRoomService roomService)
    {
        _hubContext = hubContext;
        _roomService = roomService;
    }

    public Task NotifyDrawingReceivedAsync(
        Guid roomId,
        Guid drawerId,
        DrawingStroke stroke,
        CancellationToken ct = default)
    {
        return _hubContext.Clients
            .Group(roomId.ToString())
            .SendAsync("DrawingReceived", new { RoomId = roomId, DrawerId = drawerId, Stroke = stroke }, ct);
    }

    public Task NotifyScoreUpdatedAsync(
        Guid roomId,
        IReadOnlyList<PlayerScore> scores,
        CancellationToken ct = default)
    {
        return _hubContext.Clients
            .Group(roomId.ToString())
            .SendAsync("ScoreUpdated", new { RoomId = roomId, Scores = scores }, ct);
    }

    public Task NotifyGameOverAsync(
        GameOverResult result,
        CancellationToken ct = default)
    {
        return _hubContext.Clients
            .Group(result.RoomId.ToString())
            .SendAsync("GameOver", result, ct);
    }

    public Task SendSecretWordToDrawerAsync(
        Guid roomId,
        Guid drawerId,
        object payload,
        CancellationToken ct = default)
    {
        var connectionId = _roomService.GetConnectionId(roomId, drawerId);
        if (string.IsNullOrEmpty(connectionId))
            return Task.CompletedTask;

        return _hubContext.Clients
            .Client(connectionId)
            .SendAsync("SecretWordAssigned", payload, ct);
    }
}