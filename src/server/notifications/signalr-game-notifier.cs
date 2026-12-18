using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.SignalR;
using server.hubs;

namespace server.notifications;

public sealed class SignalRGameNotifier(
    IHubContext<GameHub> hub,
    IRoomService rooms) : IGameNotifier
{
    public async Task NotifyGameStartedAsync(GameStartedNotification notification, CancellationToken ct = default)
    {
        await Room(notification.RoomId).SendAsync("GameStarted", notification, ct);
        await NotifyRoomStateAsync(notification.RoomId, ct);
    }

    public Task NotifyRoundStartedAsync(RoundStartedNotification notification, CancellationToken ct = default)
        => Room(notification.RoomId).SendAsync("RoundStarted", notification, ct);

    public Task NotifySecretWordAssignedAsync(
        Guid drawerId,
        SecretWordAssignedNotification notification,
        CancellationToken ct = default)
    {
        var connectionId = rooms.GetConnectionId(notification.RoomId, drawerId);
        return connectionId is null
            ? Task.CompletedTask
            : hub.Clients.Client(connectionId).SendAsync("SecretWordAssigned", notification, ct);
    }

    public Task NotifyHintUpdatedAsync(HintUpdatedNotification notification, CancellationToken ct = default)
        => Room(notification.RoomId).SendAsync("HintUpdated", notification, ct);

    public Task NotifyDrawingReceivedAsync(
        Guid roomId, Guid drawerId, DrawingStroke stroke, CancellationToken ct = default)
        => Room(roomId).SendAsync("DrawingReceived", new { RoomId = roomId, DrawerId = drawerId, Stroke = stroke }, ct);

    public Task NotifyGuessReceivedAsync(GuessReceivedNotification notification, CancellationToken ct = default)
        => Room(notification.RoomId).SendAsync("GuessReceived", notification, ct);

    public Task NotifyScoreUpdatedAsync(
        Guid roomId, IReadOnlyList<PlayerScore> scores, CancellationToken ct = default)
        => Room(roomId).SendAsync("ScoreUpdated", new ScoreUpdatedNotification(roomId, scores), ct);

    public Task NotifyRoundEndedAsync(RoundEndedNotification notification, CancellationToken ct = default)
        => Room(notification.RoomId).SendAsync("RoundEnded", notification, ct);

    public async Task NotifyGameOverAsync(GameOverResult result, CancellationToken ct = default)
    {
        await Room(result.RoomId).SendAsync("GameOver", result, ct);
        await NotifyRoomStateAsync(result.RoomId, ct);
    }

    public Task NotifyCanvasActionAsync(CanvasActionApplied notification)
        => Room(notification.RoomId).SendAsync("CanvasActionApplied", notification);

    public Task NotifyMatchCancelledAsync(MatchCancelledNotification notification)
        => Room(notification.RoomId).SendAsync("MatchCancelled", notification);

    private IClientProxy Room(Guid roomId) => hub.Clients.Group(roomId.ToString());

    private async Task NotifyRoomStateAsync(Guid roomId, CancellationToken ct)
    {
        if (rooms.GetRoom(roomId) is { } room)
            await Room(roomId).SendAsync("RoomUpdated", room, ct);

        await hub.Clients.All.SendAsync("RoomListUpdated", rooms.GetRooms(), ct);
    }
}
