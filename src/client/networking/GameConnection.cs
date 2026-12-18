using contracts.auth;
using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.SignalR.Client;

namespace Draw___Guess.Networking;

internal enum ConnectionStatus { Reconnecting, Connected, Disconnected }

internal sealed class GameConnection : IAsyncDisposable
{
    private readonly HubConnection _hub;
    private readonly SynchronizationContext _ui;
    private bool _disposed;

    public AuthResult Session { get; }
    public bool IsConnected => _hub.State == HubConnectionState.Connected && !IsExpired;
    public bool IsExpired => Session.ExpiresAt <= DateTimeOffset.UtcNow;
    public event Action<object>? Notification;

    public GameConnection(Uri baseAddress, AuthResult session, SynchronizationContext ui)
    {
        Session = session;
        _ui = ui;
        _hub = new HubConnectionBuilder()
            .WithUrl(new Uri(baseAddress, "hubs/game"), options =>
                options.AccessTokenProvider = () => Task.FromResult(IsExpired ? null : session.AccessToken))
            .WithAutomaticReconnect()
            .Build();

        Listen<RoomSnapshot[]>("RoomListUpdated");
        Listen<RoomSnapshot>("RoomUpdated");
        Listen<GameStartedNotification>("GameStarted");
        Listen<RoundStartedNotification>("RoundStarted");
        Listen<SecretWordAssignedNotification>("SecretWordAssigned");
        Listen<HintUpdatedNotification>("HintUpdated");
        Listen<CanvasActionApplied>("CanvasActionApplied");
        Listen<GuessReceivedNotification>("GuessReceived");
        Listen<RoomChatMessage>("RoomChatReceived");
        Listen<ScoreUpdatedNotification>("ScoreUpdated");
        Listen<RoundEndedNotification>("RoundEnded");
        Listen<GameOverResult>("GameOver");
        Listen<MatchCancelledNotification>("MatchCancelled");

        _hub.Reconnecting += _ => PublishStatus(ConnectionStatus.Reconnecting);
        _hub.Reconnected += _ => PublishStatus(ConnectionStatus.Connected);
        _hub.Closed += _ => PublishStatus(ConnectionStatus.Disconnected);
    }

    public Task ConnectAsync(CancellationToken ct = default) => _hub.StartAsync(ct);
    public Task<RoomSnapshot[]> GetRoomsAsync() => _hub.InvokeAsync<RoomSnapshot[]>("GetRooms");
    public Task<RoomSnapshot> CreateRoomAsync(CreateRoomRequest request)
        => _hub.InvokeAsync<RoomSnapshot>("CreateRoom", request);
    public Task<RoomSnapshot> JoinRoomAsync(Guid roomId) => _hub.InvokeAsync<RoomSnapshot>("JoinRoom", roomId);
    public Task LeaveRoomAsync(Guid roomId) => _hub.InvokeAsync("LeaveRoom", roomId);
    public Task StartGameAsync(Guid roomId) => _hub.InvokeAsync("StartGame", roomId);
    public Task DrawAsync(Guid roomId, Guid matchId, int roundNumber, CanvasAction action)
        => _hub.InvokeAsync("SubmitCanvasAction", roomId, matchId, roundNumber, action);
    public Task GuessAsync(Guid roomId, Guid matchId, int roundNumber, string guess)
        => _hub.InvokeAsync("SubmitRoundGuess", roomId, matchId, roundNumber, guess);
    public Task SendChatAsync(Guid roomId, string message)
        => _hub.InvokeAsync("SendRoomChat", roomId, message);

    private void Listen<T>(string method) where T : class => _hub.On<T>(method, Publish);

    private Task PublishStatus(ConnectionStatus status)
    {
        Publish(status);
        return Task.CompletedTask;
    }

    private void Publish(object notification) => _ui.Post(_ =>
    {
        if (!_disposed)
            Notification?.Invoke(notification);
    }, null);

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        Notification = null;
        await _hub.DisposeAsync().ConfigureAwait(false);
    }
}
