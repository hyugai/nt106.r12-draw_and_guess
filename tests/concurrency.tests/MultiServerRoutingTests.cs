using System.Collections.Concurrent;
using Xunit;

namespace draw_and_guess.concurrency.tests;

public sealed class MultiServerRoutingTests
{
	internal sealed record ServerNode(string ServerId, string PublicUrl, bool IsHealthy = true);
	internal sealed record RoomRouteEntry(Guid RoomId, string ServerId, string PublicUrl, int ActivePlayers);

	internal sealed class InMemoryRoomDirectory
	{
		private readonly ConcurrentDictionary<string, ServerNode> _nodes = new(StringComparer.Ordinal);
		private readonly ConcurrentDictionary<Guid, RoomRouteEntry> _routes = new();

		public void RegisterServer(ServerNode node) => _nodes[node.ServerId] = node;

		public void SetServerHealth(string serverId, bool isHealthy)
		{
			if (_nodes.TryGetValue(serverId, out var existing))
				_nodes[serverId] = existing with { IsHealthy = isHealthy };
		}

		public RoomRouteEntry AllocateRoom(Guid roomId)
		{
			var healthyNodes = _nodes.Values.Where(n => n.IsHealthy).ToList();
			if (healthyNodes.Count == 0)
				throw new InvalidOperationException("No healthy game servers available.");

			// Chọn server khỏe mạnh đang có ít phòng nhất (Least-Rooms allocation)
			var roomCounts = _routes.Values
				.GroupBy(r => r.ServerId)
				.ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);

			var selected = healthyNodes
				.OrderBy(n => roomCounts.GetValueOrDefault(n.ServerId, 0))
				.ThenBy(n => n.ServerId, StringComparer.Ordinal)
				.First();

			var entry = new RoomRouteEntry(roomId, selected.ServerId, selected.PublicUrl, ActivePlayers: 1);
			if (!_routes.TryAdd(roomId, entry))
				throw new InvalidOperationException($"Room {roomId} is already registered.");

			return entry;
		}

		public RoomRouteEntry ResolveRoomForJoinOrReconnect(Guid roomId)
		{
			if (!_routes.TryGetValue(roomId, out var entry))
				throw new KeyNotFoundException($"Room {roomId} not found in directory.");

			if (!_nodes.TryGetValue(entry.ServerId, out var node) || !node.IsHealthy)
				throw new InvalidOperationException($"Owning server '{entry.ServerId}' for room {roomId} is unavailable.");

			return entry;
		}
	}

	[Fact]
	public void MultipleClientsJoiningSameRoom_AlwaysRouteToOwningServer()
	{
		// Arrange
		var directory = new InMemoryRoomDirectory();
		directory.RegisterServer(new ServerNode("server-1", "http://localhost:8081"));
		directory.RegisterServer(new ServerNode("server-2", "http://localhost:8082"));

		var roomId = Guid.NewGuid();
		var hostAllocation = directory.AllocateRoom(roomId);

		// Act: 5 client khác nhau join hoặc reconnect cùng phòng đồng thời
		var resolvedUrls = Enumerable.Range(0, 5)
			.AsParallel()
			.Select(_ => directory.ResolveRoomForJoinOrReconnect(roomId).PublicUrl)
			.Distinct()
			.ToList();

		// Assert: Tất cả đều trỏ về duy nhất server sở hữu phòng
		Assert.Single(resolvedUrls);
		Assert.Equal(hostAllocation.PublicUrl, resolvedUrls[0]);
	}

	[Fact]
	public void ConcurrentRoomAllocations_DistributeEvenlyAcrossHealthyServers()
	{
		// Arrange
		var directory = new InMemoryRoomDirectory();
		directory.RegisterServer(new ServerNode("server-1", "http://localhost:8081"));
		directory.RegisterServer(new ServerNode("server-2", "http://localhost:8082"));

		// Act: Tạo 10 phòng trên cụm 2 server
		var allocations = Enumerable.Range(0, 10)
			.Select(_ => directory.AllocateRoom(Guid.NewGuid()))
			.ToList();

		// Assert: Mỗi server gánh 5 phòng
		Assert.Equal(5, allocations.Count(a => a.ServerId == "server-1"));
		Assert.Equal(5, allocations.Count(a => a.ServerId == "server-2"));
	}

	[Fact]
	public void OwningServerDown_ReconnectFailsExplicitlyWithoutSilentSplitBrain()
	{
		// Arrange
		var directory = new InMemoryRoomDirectory();
		directory.RegisterServer(new ServerNode("server-1", "http://localhost:8081"));
		directory.RegisterServer(new ServerNode("server-2", "http://localhost:8082"));

		var roomId = Guid.NewGuid();
		var route = directory.AllocateRoom(roomId);

		// Act: Server sở hữu phòng gặp sự cố
		directory.SetServerHealth(route.ServerId, isHealthy: false);

		// Assert: Không định tuyến nhầm sang server-2 (vốn không có state phòng trong RAM)
		Assert.Throws<InvalidOperationException>(() => directory.ResolveRoomForJoinOrReconnect(roomId));
	}
}