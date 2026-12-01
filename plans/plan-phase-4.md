# phase-4: define public contracts
## step-14
```bash
cat > "src/contracts/player-identity.cs" <<EOF
namespace draw_and_guess.contracts;

public sealed record PlayerIdentity(
    Guid UserId,
    string Username
);
EOF
```

```bash
cat > "src/contracts/auth/auth-contracts.cs" <<EOF
namespace draw_and_guess.contracts.auth;

public sealed record LoginRequest(
    string Username,
    string Password
);

public sealed record RegisterRequest(
    string Username,
    string Password
);

public sealed record AuthResult(
    Guid UserId,
    string Username,
    string AccessToken
);

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default);

    Task<AuthResult?> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default);
}
EOF
```

```bash
cat > "src/contracts/rooms/room-contracts.cs" <<EOF
namespace draw_and_guess.contracts.rooms;

public sealed record CreateRoomRequest(
    string Name,
    int MaxPlayers
);

public sealed record RoomPlayer(
    Guid UserId,
    string Username
);

public sealed record RoomSnapshot(
    Guid RoomId,
    string Name,
    Guid HostId,
    int MaxPlayers,
    IReadOnlyList<RoomPlayer> Players,
    bool IsPlaying
);

public interface IRoomService
{
    RoomSnapshot CreateRoom(
        CreateRoomRequest request,
        PlayerIdentity player,
        string connectionId);

    RoomSnapshot JoinRoom(
        Guid roomId,
        PlayerIdentity player,
        string connectionId);

    RoomSnapshot? GetRoom(Guid roomId);

    IReadOnlyList<RoomSnapshot> GetRooms();

    void LeaveRoom(
        Guid roomId,
        Guid userId,
        string connectionId);
}
EOF
```

```bash
cat > "src/contracts/gameplay/game-contracts.cs" <<EOF
namespace drawandguess.contracts.gameplay;

public sealed record DrawingPoint(
    float X,
    float Y
);

public sealed record DrawingStroke(
    DrawingPoint Start,
    DrawingPoint End,
    string Color,
    float Width
);

public sealed record PlayerScore(
    Guid UserId,
    string Username,
    int Score
);

public sealed record GameOverResult(
    Guid MatchId,
    Guid RoomId,
    IReadOnlyList<PlayerScore> Scores
);

public interface IGameService
{
    Task StartGameAsync(
        Guid roomId,
        Guid callerId,
        CancellationToken ct = default);

    Task SubmitGuessAsync(
        Guid roomId,
        Guid callerId,
        string guess,
        CancellationToken ct = default);

    Task SubmitDrawingAsync(
        Guid roomId,
        Guid callerId,
        DrawingStroke stroke,
        CancellationToken ct = default);
}
EOF
```

```bash
cat > "src/contracts/history/match-completed-event.cs" <<EOF
namespace draw_and_guess.contracts.history;

public sealed record MatchPlayerResult(
    Guid UserId,
    string Username,
    int FinalScore
);

public sealed record MatchCompletedEvent(
    Guid MatchId,
    Guid RoomId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<MatchPlayerResult> Players
);

public interface IMatchEventPublisher
{
    ValueTask PublishAsync(
        MatchCompletedEvent match,
        CancellationToken ct = default);
}
EOF
```
