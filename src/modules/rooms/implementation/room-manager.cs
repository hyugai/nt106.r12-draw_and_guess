using System.Collections.Concurrent;
using contracts;
using contracts.rooms;

namespace rooms.implementation;

public sealed class RoomManager : IRoomService
{
    private readonly ConcurrentDictionary<Guid, Room> _rooms = new();
    private readonly ConcurrentDictionary<string, (Guid RoomId, Guid UserId)> _connectionIndex = new();
    public string? GetConnectionId(Guid roomId, Guid userId)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            return null;

        lock (room.SyncRoot)
        {
            return room.GetConnectionId(userId);
        }
    }

    public RoomSnapshot CreateRoom(CreateRoomRequest request, PlayerIdentity player, string connectionId)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Tên phòng không được để trống.", nameof(request));

        if (request.MaxPlayers is < 2 or > 12)
            throw new ArgumentOutOfRangeException(nameof(request), "Số người chơi tối đa phải từ 2 đến 12.");

        var roomId = Guid.NewGuid();
        var room = new Room(roomId, request.Name.Trim(), player.UserId, request.MaxPlayers);

        lock (room.SyncRoot)
        {
            room.AddOrReconnectPlayer(player.UserId, player.Username, connectionId);
            _rooms[roomId] = room;
            _connectionIndex[connectionId] = (roomId, player.UserId);
            return room.ToSnapshot();
        }
    }

    public RoomSnapshot JoinRoom(Guid roomId, PlayerIdentity player, string connectionId)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            throw new KeyNotFoundException("Không tìm thấy phòng.");

        lock (room.SyncRoot)
        {
            if (!_rooms.ContainsKey(roomId))
                throw new KeyNotFoundException("Phòng đã đóng.");

            room.AddOrReconnectPlayer(player.UserId, player.Username, connectionId);
            _connectionIndex[connectionId] = (roomId, player.UserId);
            return room.ToSnapshot();
        }
    }

    public RoomSnapshot? GetRoom(Guid roomId)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            return null;

        lock (room.SyncRoot)
        {
            return room.ToSnapshot();
        }
    }

    public IReadOnlyList<RoomSnapshot> GetRooms()
    {
        var snapshots = new List<RoomSnapshot>();
        foreach (var room in _rooms.Values)
        {
            lock (room.SyncRoot)
            {
                if (!room.IsEmpty)
                    snapshots.Add(room.ToSnapshot());
            }
        }
        return snapshots.AsReadOnly();
    }

    public void LeaveRoom(Guid roomId, Guid userId, string connectionId)
    {
        _connectionIndex.TryRemove(connectionId, out _);

        if (!_rooms.TryGetValue(roomId, out var room))
            return;

        lock (room.SyncRoot)
        {
            room.RemovePlayer(userId);
            if (room.IsEmpty)
            {
                _rooms.TryRemove(roomId, out _);
            }
        }
    }

    public RoomSnapshot? HandleDisconnect(string connectionId)
    {
        if (!_connectionIndex.TryRemove(connectionId, out var entry))
            return null;

        if (!_rooms.TryGetValue(entry.RoomId, out var room))
            return null;

        lock (room.SyncRoot)
        {
            room.RemovePlayer(entry.UserId);
            if (room.IsEmpty)
            {
                _rooms.TryRemove(entry.RoomId, out _);
                return null;
            }
            return room.ToSnapshot();
        }
    }

    public RoomSnapshot SetPlayingState(Guid roomId, Guid userId, bool isPlaying)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            throw new KeyNotFoundException("Không tìm thấy phòng.");

        lock (room.SyncRoot)
        {
            room.SetPlaying(userId, isPlaying);
            return room.ToSnapshot();
        }
    }
}