using contracts.rooms;

namespace rooms.implementation;

internal sealed class RoomMember
{
    public Guid UserId { get; }
    public string Username { get; }
    public string ConnectionId { get; set; }

    public RoomMember(Guid userId, string username, string connectionId)
    {
        UserId = userId;
        Username = username;
        ConnectionId = connectionId;
    }
    public RoomPlayer ToContract() => new(UserId, Username);
}