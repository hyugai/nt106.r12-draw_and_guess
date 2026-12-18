using contracts;
using contracts.rooms;
using rooms.implementation;

namespace rooms.tests;

public sealed class RoomManagerTests
{
    private static PlayerIdentity CreatePlayer(string name) => new(Guid.NewGuid(), name);

    [Fact]
    public void CreateAndValidJoin_ReturnsConsistentSnapshot()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");
        var guest = CreatePlayer("Guest");

        var created = manager.CreateRoom(new CreateRoomRequest("Phong Vui", 4), host, "conn-1");
        var joined = manager.JoinRoom(created.RoomId, guest, "conn-2");

        Assert.Equal(created.RoomId, joined.RoomId);
        Assert.Equal(host.UserId, joined.HostId);
        Assert.Equal(2, joined.Players.Count);
        Assert.Contains(joined.Players, p => p.UserId == guest.UserId);
    }

    [Fact]
    public void JoinRoom_MissingOrFullRoom_ThrowsException()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");
        var p2 = CreatePlayer("P2");
        var p3 = CreatePlayer("P3");

        Assert.Throws<KeyNotFoundException>(() => manager.JoinRoom(Guid.NewGuid(), p2, "conn-2"));

        var room = manager.CreateRoom(new CreateRoomRequest("Phong 2 Nguoi", 2), host, "conn-1");
        manager.JoinRoom(room.RoomId, p2, "conn-2");

        Assert.Throws<InvalidOperationException>(() => manager.JoinRoom(room.RoomId, p3, "conn-3"));
    }

    [Fact]
    public void DuplicateJoinOrReconnect_UpdatesConnectionWithoutDuplicatingPlayer()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");

        var room = manager.CreateRoom(new CreateRoomRequest("Phong Test", 4), host, "conn-old");
        var rejoined = manager.JoinRoom(room.RoomId, host, "conn-new");

        Assert.Single(rejoined.Players);
        Assert.Equal("conn-new", manager.GetConnectionId(room.RoomId, host.UserId));
        Assert.Null(manager.HandleDisconnect("conn-old"));
        Assert.Single(manager.GetRoom(room.RoomId)!.Players);
    }

    [Fact]
    public void SetPlayingState_ByNonHost_ThrowsUnauthorized()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");
        var guest = CreatePlayer("Guest");

        var room = manager.CreateRoom(new CreateRoomRequest("Phong Test", 4), host, "conn-1");
        manager.JoinRoom(room.RoomId, guest, "conn-2");

        Assert.Throws<UnauthorizedAccessException>(() =>
            manager.SetPlayingState(room.RoomId, guest.UserId, true));
    }

    [Fact]
    public void HostDeparture_TransfersHostToNextPlayer_AndCleansUpWhenEmpty()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");
        var nextHost = CreatePlayer("NextHost");

        var room = manager.CreateRoom(new CreateRoomRequest("Phong Test", 4), host, "conn-1");
        manager.JoinRoom(room.RoomId, nextHost, "conn-2");

        manager.LeaveRoom(room.RoomId, host.UserId, "conn-1");
        var afterHostLeft = manager.GetRoom(room.RoomId);

        Assert.NotNull(afterHostLeft);
        Assert.Equal(nextHost.UserId, afterHostLeft.HostId);
        Assert.Single(afterHostLeft.Players);

        var afterLastLeft = manager.HandleDisconnect("conn-2");
        Assert.Null(afterLastLeft);
        Assert.Null(manager.GetRoom(room.RoomId));
    }

    [Fact]
    public async Task SimultaneousJoins_OnOneRemainingSlot_AllowsOnlyOnePlayer()
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");
        var room = manager.CreateRoom(new CreateRoomRequest("Phong Tranh Cho", 2), host, "conn-host");

        var contenders = Enumerable.Range(1, 10)
            .Select(i => (Player: CreatePlayer($"Player-{i}"), Conn: $"conn-{i}"))
            .ToList();

        var tasks = contenders.Select(c => Task.Run(() =>
        {
            try
            {
                manager.JoinRoom(room.RoomId, c.Player, c.Conn);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }));

        var results = await Task.WhenAll(tasks);

        Assert.Equal(1, results.Count(success => success));
        Assert.Equal(2, manager.GetRoom(room.RoomId)!.Players.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CreateRoom_ValidInitialHintCount_PersistsInSnapshot(int initialHintCount)
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");

        var created = manager.CreateRoom(
            new CreateRoomRequest("Phong Goi Y", 4, RoundCount: 3, InitialHintCount: initialHintCount),
            host,
            "conn-1");

        Assert.Equal(initialHintCount, created.InitialHintCount);
        Assert.Equal(initialHintCount, manager.GetRoom(created.RoomId)!.InitialHintCount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void CreateRoom_InvalidInitialHintCount_ThrowsArgumentOutOfRange(int invalidHintCount)
    {
        var manager = new RoomManager();
        var host = CreatePlayer("Host");

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            manager.CreateRoom(new CreateRoomRequest("Phong Loi", 4, InitialHintCount: invalidHintCount), host, "conn-1"));
    }
}