using contracts;
using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using rooms.implementation;
using server.hubs;
using System.Security.Claims;

namespace rooms.tests;

public sealed class GameHubTests
{
    private static (GameHub Hub, FakeGroupManager Groups, FakeHubClients Clients) CreateHub(
        IRoomService roomService,
        Guid userId,
        string username,
        string connectionId)
    {
        var groups = new FakeGroupManager();
        var clients = new FakeHubClients();
        var context = new FakeHubCallerContext(userId, username, connectionId);

        var hub = new GameHub(roomService, new FakeGameService())
        {
            Groups = groups,
            Clients = clients,
            Context = context
        };

        return (hub, groups, clients);
    }

    [Fact]
    public async Task JoinRoom_WhenSuccessful_AddsConnectionToGroupAndBroadcastsRoomUpdated()
    {
        var roomService = new RoomManager();
        var host = new PlayerIdentity(Guid.NewGuid(), "Host");
        var created = roomService.CreateRoom(new CreateRoomRequest("Phong Hub", 4), host, "conn-host");

        var guestId = Guid.NewGuid();
        var (hub, groups, clients) = CreateHub(roomService, guestId, "Guest", "conn-guest");

        var snapshot = await hub.JoinRoom(created.RoomId);

        Assert.Equal(2, snapshot.Players.Count);
        Assert.Contains(("conn-guest", created.RoomId.ToString()), groups.AddedConnections);
        Assert.Contains(clients.SentMessages, m =>
            m.Target == $"Group:{created.RoomId}" && m.Method == "RoomUpdated");
        Assert.Contains(clients.SentMessages, m =>
            m.Target == "All" && m.Method == "RoomListUpdated");
    }

    [Fact]
    public async Task JoinRoom_WhenRoomIsFull_DoesNotAddToGroupOrBroadcast()
    {
        var roomService = new RoomManager();
        var host = new PlayerIdentity(Guid.NewGuid(), "Host");
        var p2 = new PlayerIdentity(Guid.NewGuid(), "P2");

        var created = roomService.CreateRoom(new CreateRoomRequest("Phong Day", 2), host, "conn-1");
        roomService.JoinRoom(created.RoomId, p2, "conn-2");

        var (hub, groups, clients) = CreateHub(roomService, Guid.NewGuid(), "P3", "conn-3");

        await Assert.ThrowsAsync<InvalidOperationException>(() => hub.JoinRoom(created.RoomId));
        Assert.Empty(groups.AddedConnections);
        Assert.Empty(clients.SentMessages);
    }


    private sealed class FakeGroupManager : IGroupManager
    {
        public List<(string ConnectionId, string GroupName)> AddedConnections { get; } = new();
        public List<(string ConnectionId, string GroupName)> RemovedConnections { get; } = new();

        public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            AddedConnections.Add((connectionId, groupName));
            return Task.CompletedTask;
        }

        public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            RemovedConnections.Add((connectionId, groupName));
            return Task.CompletedTask;
        }
    }

    private sealed class FakeHubClients : IHubCallerClients
    {
        public List<(string Target, string Method, object?[] Args)> SentMessages { get; } = new();

        public IClientProxy All => new RecordingClientProxy("All", SentMessages);
        public IClientProxy Caller => new RecordingClientProxy("Caller", SentMessages);
        public IClientProxy Others => new RecordingClientProxy("Others", SentMessages);

        public IClientProxy Group(string groupName) => new RecordingClientProxy($"Group:{groupName}", SentMessages);
        public IClientProxy Client(string connectionId) => new RecordingClientProxy($"Client:{connectionId}", SentMessages);
        public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => All;
        public IClientProxy Clients(IReadOnlyList<string> connectionIds) => All;
        public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => Group(groupName);
        public IClientProxy Groups(IReadOnlyList<string> groupNames) => All;
        public IClientProxy OthersInGroup(string groupName) => Group(groupName);
        public IClientProxy User(string userId) => All;
        public IClientProxy Users(IReadOnlyList<string> userIds) => All;
    }

    private sealed class RecordingClientProxy : IClientProxy
    {
        private readonly string _target;
        private readonly List<(string Target, string Method, object?[] Args)> _messages;

        public RecordingClientProxy(string target, List<(string Target, string Method, object?[] Args)> messages)
        {
            _target = target;
            _messages = messages;
        }

        public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
        {
            _messages.Add((_target, method, args));
            return Task.CompletedTask;
        }
    }

    private sealed class FakeHubCallerContext : HubCallerContext
    {
        public FakeHubCallerContext(Guid userId, string username, string connectionId)
        {
            ConnectionId = connectionId;
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username)
            };
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        public override string ConnectionId { get; }
        public override string? UserIdentifier => User?.FindFirstValue(ClaimTypes.NameIdentifier);
        public override ClaimsPrincipal? User { get; }
        public override IDictionary<object, object?> Items { get; } = new Dictionary<object, object?>();
        public override IFeatureCollection Features { get; } = new FeatureCollection();
        public override CancellationToken ConnectionAborted => CancellationToken.None;
        public override void Abort() { }
    }
    private sealed class FakeGameService : IGameService
    {
        public Task SubmitCanvasActionAsync(Guid roomId, Guid callerId, Guid matchId, int roundNumber,
            CanvasAction action, CancellationToken ct = default) => Task.CompletedTask;

        public Task SubmitRoundGuessAsync(Guid roomId, Guid callerId, Guid matchId, int roundNumber,
            string guess, CancellationToken ct = default) => Task.CompletedTask;

        public Task LeaveRoomAsync(Guid roomId, Guid callerId, string connectionId) => Task.CompletedTask;

        public Task StartGameAsync(Guid roomId, Guid callerId, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task SubmitDrawingAsync(Guid roomId, Guid callerId, DrawingStroke stroke, CancellationToken ct = default)
            => Task.CompletedTask;
    }
}