using contracts;
using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;


namespace server.hubs;

[Authorize]
public sealed class GameHub : Hub
{
    private readonly IRoomService _roomService;
    private readonly IGameService _gameService;

    public GameHub(IRoomService roomService, IGameService gameService)
    {
        _roomService = roomService;
        _gameService = gameService;
    }

    public string Ping() => "Pong";

    public async Task StartGame(Guid roomId)
    {
        var player = GetRoomPlayer(roomId);
        await _gameService.StartGameAsync(roomId, player.UserId, Context.ConnectionAborted);
    }

    public async Task SubmitGuess(Guid roomId, string guess)
    {
        var player = GetRoomPlayer(roomId);
        await _gameService.SubmitGuessAsync(roomId, player.UserId, guess, Context.ConnectionAborted);
    }

    public async Task SubmitDrawing(Guid roomId, DrawingStroke stroke)
    {
        var player = GetRoomPlayer(roomId);
        await _gameService.SubmitDrawingAsync(roomId, player.UserId, stroke, Context.ConnectionAborted);
    }

    public Task SubmitCanvasAction(Guid roomId, Guid matchId, int roundNumber, CanvasAction action)
    {
        var player = GetRoomPlayer(roomId);
        return _gameService.SubmitCanvasActionAsync(roomId, player.UserId, matchId, roundNumber,
            action, Context.ConnectionAborted);
    }

    public Task SubmitRoundGuess(Guid roomId, Guid matchId, int roundNumber, string guess)
    {
        var player = GetRoomPlayer(roomId);
        return _gameService.SubmitRoundGuessAsync(roomId, player.UserId, matchId, roundNumber,
            guess, Context.ConnectionAborted);
    }

    public async Task SendRoomChat(Guid roomId, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        string trimmed = message.Trim();
        if (trimmed.Length > 200)
            trimmed = trimmed[..200];

        var player = GetRoomPlayer(roomId);

        // Free chat would let the drawer or a player who already guessed reveal the word.
        if (_roomService.GetRoom(roomId) is { IsPlaying: true })
            throw new HubException("Trận đang diễn ra, chỉ có thể đoán từ.");

        await Clients.Group(roomId.ToString()).SendAsync(
            "RoomChatReceived",
            new RoomChatMessage(roomId, player.UserId, player.Username, trimmed),
            Context.ConnectionAborted);
    }

    public async Task<RoomSnapshot> CreateRoom(CreateRoomRequest request)
    {
        if (_roomService.GetRoomIdForConnection(Context.ConnectionId) is not null)
            throw new HubException("Hãy rời phòng hiện tại trước.");

        var player = GetCurrentPlayer();
        var snapshot = _roomService.CreateRoom(request, player, Context.ConnectionId);

        await Groups.AddToGroupAsync(Context.ConnectionId, snapshot.RoomId.ToString());
        await Clients.All.SendAsync("RoomListUpdated", _roomService.GetRooms());

        return snapshot;
    }

    public async Task<RoomSnapshot> JoinRoom(Guid roomId)
    {
        if (_roomService.GetRoomIdForConnection(Context.ConnectionId) is { } current && current != roomId)
            throw new HubException("Hãy rời phòng hiện tại trước.");

        var player = GetCurrentPlayer();
        var previousConnection = _roomService.GetConnectionId(roomId, player.UserId);
        var snapshot = _roomService.JoinRoom(roomId, player, Context.ConnectionId);

        var groupName = snapshot.RoomId.ToString();
        if (previousConnection is not null && previousConnection != Context.ConnectionId)
            await Groups.RemoveFromGroupAsync(previousConnection, groupName);

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        await Clients.Group(groupName).SendAsync("RoomUpdated", snapshot);
        await Clients.All.SendAsync("RoomListUpdated", _roomService.GetRooms());

        return snapshot;
    }

    public async Task LeaveRoom(Guid roomId)
    {
        var player = GetCurrentPlayer();
        await _gameService.LeaveRoomAsync(roomId, player.UserId, Context.ConnectionId);

        var groupName = roomId.ToString();
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        var updatedRoom = _roomService.GetRoom(roomId);
        if (updatedRoom is not null)
        {
            await Clients.Group(groupName).SendAsync("RoomUpdated", updatedRoom);
        }

        await Clients.All.SendAsync("RoomListUpdated", _roomService.GetRooms());
    }

    public IReadOnlyList<RoomSnapshot> GetRooms()
    {
        return _roomService.GetRooms();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_roomService.GetRoomIdForConnection(Context.ConnectionId) is { } roomId)
        {
            await _gameService.LeaveRoomAsync(roomId, GetCurrentPlayer().UserId, Context.ConnectionId);
            if (_roomService.GetRoom(roomId) is { } updatedRoom)
                await Clients.Group(roomId.ToString()).SendAsync("RoomUpdated", updatedRoom);
        }

        await Clients.All.SendAsync("RoomListUpdated", _roomService.GetRooms());
        await base.OnDisconnectedAsync(exception);
    }

    private PlayerIdentity GetRoomPlayer(Guid roomId)
    {
        var player = GetCurrentPlayer();
        if (_roomService.GetConnectionId(roomId, player.UserId) != Context.ConnectionId)
            throw new HubException("Bạn chưa ở trong phòng này.");

        return player;
    }

    private PlayerIdentity GetCurrentPlayer()
    {
        var userIdClaim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? Context.User?.FindFirstValue("sub");

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new HubException("Không xác định được danh tính người chơi.");
        }

        var username = Context.User?.FindFirstValue(ClaimTypes.Name)
                       ?? Context.User?.FindFirstValue("unique_name")
                       ?? "Player";

        return new PlayerIdentity(userId, username);
    }
}
