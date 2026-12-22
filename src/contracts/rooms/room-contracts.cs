namespace contracts.rooms;

public static class RoomRules
{
    public const int MinimumRoundPlayers = 3;
    public const int MaximumPlayers = 12;
    public const int MaximumNameLength = 64;
    public const int MinimumRounds = 3;
    public const int MaximumRounds = 10;
    public const int MinimumInitialHints = 0;
    public const int MaximumHints = 3;
}

public enum WordLanguage
{
    English = 0,
    Vietnamese = 1
}

public sealed record CreateRoomRequest(
    string Name,
    int MaxPlayers,
    int? RoundCount = null,
    int InitialHintCount = 0,
    WordLanguage WordLanguage = WordLanguage.English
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
    bool IsPlaying,
    int? RoundCount = null,
    int InitialHintCount = 0,
    WordLanguage WordLanguage = WordLanguage.English
);

public sealed record RoomChatMessage(
    Guid RoomId,
    Guid SenderId,
    string SenderUsername,
    string Text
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
    bool TryLeaveRoom(Guid roomId, Guid userId, string connectionId);
    RoomSnapshot? HandleDisconnect(string connectionId);
    Guid? GetRoomIdForConnection(string connectionId);
    RoomSnapshot SetPlayingState(Guid roomId, Guid userId, bool isPlaying, int minimumPlayers = 0);
    void EndMatch(Guid roomId);
    string? GetConnectionId(Guid roomId, Guid userId);
}
