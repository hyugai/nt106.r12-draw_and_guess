namespace contracts.rooms;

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
    RoomSnapshot? HandleDisconnect(string connectionId);
    RoomSnapshot SetPlayingState(Guid roomId, Guid userId, bool isPlaying, int minimumPlayers = 0);
    void EndMatch(Guid roomId);
    string? GetConnectionId(Guid roomId, Guid userId);
}
