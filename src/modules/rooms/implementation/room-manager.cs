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

        if (request.Name.Trim().Length > RoomRules.MaximumNameLength)
            throw new ArgumentException($"Tên phòng tối đa {RoomRules.MaximumNameLength} ký tự.", nameof(request));

        if (request.MaxPlayers is < 2 or > RoomRules.MaximumPlayers)
            throw new ArgumentOutOfRangeException(nameof(request), "Số người chơi tối đa phải từ 2 đến 12.");
        if (request.RoundCount is < RoomRules.MinimumRounds or > RoomRules.MaximumRounds)
            throw new ArgumentOutOfRangeException(nameof(request), "Số vòng phải từ 3 đến 10.");
        if (request.InitialHintCount is < RoomRules.MinimumInitialHints or > RoomRules.MaximumHints)
            throw new ArgumentOutOfRangeException(nameof(request), "Số chữ cái gợi ý ban đầu phải từ 0 đến 3.");

        if (!Enum.IsDefined(request.WordLanguage))
            throw new ArgumentOutOfRangeException(nameof(request), "Ngôn ngữ từ không hợp lệ.");

        var roomId = Guid.NewGuid();
        var room = new Room(
            roomId,
            request.Name.Trim(),
            player.UserId,
            request.MaxPlayers,
            request.RoundCount,
            request.InitialHintCount,
            request.WordLanguage);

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

            var previousConnection = room.GetConnectionId(player.UserId);
            room.AddOrReconnectPlayer(player.UserId, player.Username, connectionId);
            _connectionIndex[connectionId] = (roomId, player.UserId);
            if (previousConnection is not null && previousConnection != connectionId)
                _connectionIndex.TryRemove(new KeyValuePair<string, (Guid, Guid)>(previousConnection, (roomId, player.UserId)));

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
        => TryLeaveRoom(roomId, userId, connectionId);

    public bool TryLeaveRoom(Guid roomId, Guid userId, string connectionId)
        => TryLeaveRoom(roomId, userId, connectionId, out _);

    private bool TryLeaveRoom(Guid roomId, Guid userId, string connectionId, out RoomSnapshot? snapshot)
    {
        snapshot = null;
        if (!_rooms.TryGetValue(roomId, out var room))
            return false;

        lock (room.SyncRoot)
        {
            if (room.GetConnectionId(userId) != connectionId)
                return false;

            _connectionIndex.TryRemove(new KeyValuePair<string, (Guid, Guid)>(connectionId, (roomId, userId)));
            room.RemovePlayer(userId);
            if (room.IsEmpty)
                _rooms.TryRemove(roomId, out _);
            else
                snapshot = room.ToSnapshot();
            return true;
        }
    }

    public RoomSnapshot? HandleDisconnect(string connectionId)
        => _connectionIndex.TryGetValue(connectionId, out var entry) &&
            TryLeaveRoom(entry.RoomId, entry.UserId, connectionId, out var snapshot) ? snapshot : null;

    public Guid? GetRoomIdForConnection(string connectionId)
        => _connectionIndex.TryGetValue(connectionId, out var entry) ? entry.RoomId : null;

    public RoomSnapshot SetPlayingState(Guid roomId, Guid userId, bool isPlaying, int minimumPlayers = 0)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            throw new KeyNotFoundException("Không tìm thấy phòng.");

        lock (room.SyncRoot)
        {
            if (!_rooms.ContainsKey(roomId))
                throw new KeyNotFoundException("Không tìm thấy phòng.");

            room.SetPlaying(userId, isPlaying, minimumPlayers);
            return room.ToSnapshot();
        }
    }

    public void EndMatch(Guid roomId)
    {
        if (_rooms.TryGetValue(roomId, out var room))
        {
            lock (room.SyncRoot)
            {
                room.EndMatch();
            }
        }
    }
}
