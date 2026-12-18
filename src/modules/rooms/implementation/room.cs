using contracts.rooms;

namespace rooms.implementation;

internal sealed class Room
{
    public string? GetConnectionId(Guid userId)
    => _members.TryGetValue(userId, out var member) ? member.ConnectionId : null;
    private readonly Dictionary<Guid, RoomMember> _members = new();
    private readonly List<Guid> _joinOrder = new();

    public object SyncRoot { get; } = new();
    public Guid RoomId { get; }
    public string Name { get; }
    public Guid HostId { get; private set; }
    public int MaxPlayers { get; }
    public int? RoundCount { get; }
    public int InitialHintCount { get; }
    public WordLanguage WordLanguage { get; }
    public bool IsPlaying { get; private set; }

    public Room(
        Guid roomId,
        string name,
        Guid hostId,
        int maxPlayers,
        int? roundCount,
        int initialHintCount = 0,
        WordLanguage wordLanguage = WordLanguage.English)
    {
        RoomId = roomId;
        Name = name;
        HostId = hostId;
        MaxPlayers = maxPlayers;
        RoundCount = roundCount;
        InitialHintCount = initialHintCount;
        WordLanguage = wordLanguage;
    }

    public bool IsEmpty => _members.Count == 0;
    public int PlayerCount => _members.Count;
    public bool ContainsPlayer(Guid userId) => _members.ContainsKey(userId);

    public void AddOrReconnectPlayer(Guid userId, string username, string connectionId)
    {
        if (_members.TryGetValue(userId, out var existing))
        {
            existing.ConnectionId = connectionId;
            return;
        }

        if (IsPlaying)
            throw new InvalidOperationException("Phòng đang trong trận đấu, không thể tham gia.");

        if (_members.Count >= MaxPlayers)
            throw new InvalidOperationException("Phòng đã đầy.");

        _members[userId] = new RoomMember(userId, username, connectionId);
        _joinOrder.Add(userId);
    }

    public bool RemovePlayer(Guid userId)
    {
        if (!_members.Remove(userId))
            return false;

        _joinOrder.Remove(userId);

        if (HostId == userId && _joinOrder.Count > 0)
        {
            HostId = _joinOrder[0];
        }

        return true;
    }

    public void SetPlaying(Guid requesterId, bool isPlaying, int minimumPlayers)
    {
        if (HostId != requesterId)
            throw new UnauthorizedAccessException("Chỉ chủ phòng mới có quyền bắt đầu/dừng trận đấu.");

        if (isPlaying && PlayerCount < minimumPlayers)
            throw new InvalidOperationException($"At least {minimumPlayers} players are required to start.");

        IsPlaying = isPlaying;
    }

    public void EndMatch() => IsPlaying = false;

    public RoomSnapshot ToSnapshot()
    {
        var players = _joinOrder
            .Where(_members.ContainsKey)
            .Select(id => _members[id].ToContract())
            .ToList()
            .AsReadOnly();

        return new RoomSnapshot(
            RoomId,
            Name,
            HostId,
            MaxPlayers,
            players,
            IsPlaying,
            RoundCount,
            InitialHintCount,
            WordLanguage
        );
    }
}
