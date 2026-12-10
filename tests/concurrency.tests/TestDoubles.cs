using System.Collections.Concurrent;
using contracts;
using contracts.gameplay;
using contracts.history;
using contracts.rooms;

namespace draw_and_guess.concurrency.tests;

internal sealed class FakeRoomService : IRoomService
{
	private readonly ConcurrentDictionary<Guid, RoomSnapshot> _rooms = new();

	public void SeedRoom(RoomSnapshot room) => _rooms[room.RoomId] = room;

	public RoomSnapshot? GetRoom(Guid roomId)
		=> _rooms.TryGetValue(roomId, out var room) ? room : null;

	public RoomSnapshot CreateRoom(CreateRoomRequest request, PlayerIdentity player, string connectionId)
		=> throw new NotSupportedException();

	public RoomSnapshot JoinRoom(Guid roomId, PlayerIdentity player, string connectionId)
		=> throw new NotSupportedException();

	public IReadOnlyList<RoomSnapshot> GetRooms() => _rooms.Values.ToArray();

	public void LeaveRoom(Guid roomId, Guid userId, string connectionId)
		=> throw new NotSupportedException();
}

internal sealed class FakeGameNotifier : IGameNotifier
{
	public ConcurrentQueue<string> EventLog { get; } = new();
	public ConcurrentBag<GameStartedNotification> GameStartedEvents { get; } = [];
	public ConcurrentBag<RoundStartedNotification> RoundStartedEvents { get; } = [];
	public ConcurrentBag<RoundEndedNotification> RoundEndedEvents { get; } = [];
	public ConcurrentBag<GuessReceivedNotification> GuessEvents { get; } = [];
	public ConcurrentQueue<(Guid RoomId, IReadOnlyList<PlayerScore> Scores)> ScoreEvents { get; } = new();
	public ConcurrentBag<GameOverResult> GameOverEvents { get; } = [];

	public ConcurrentDictionary<(Guid RoomId, int RoundNumber), string> AssignedSecretWords { get; } = new();
	public ConcurrentDictionary<(Guid RoomId, int RoundNumber), Guid> AssignedDrawers { get; } = new();

	public Func<RoundEndedNotification, CancellationToken, Task>? OnNotifyRoundEnded { get; set; }
	public Func<GuessReceivedNotification, CancellationToken, Task>? OnNotifyGuessReceived { get; set; }

	public Task NotifyGameStartedAsync(GameStartedNotification notification, CancellationToken ct = default)
	{
		EventLog.Enqueue($"GameStarted:{notification.RoomId}");
		GameStartedEvents.Add(notification);
		return Task.CompletedTask;
	}

	public Task NotifyRoundStartedAsync(RoundStartedNotification notification, CancellationToken ct = default)
	{
		EventLog.Enqueue($"RoundStarted:{notification.RoomId}:R{notification.RoundNumber}");
		RoundStartedEvents.Add(notification);
		return Task.CompletedTask;
	}

	public Task NotifySecretWordAssignedAsync(
		Guid drawerId,
		SecretWordAssignedNotification notification,
		CancellationToken ct = default)
	{
		var secretWord = ExtractStringProperty(notification, "SecretWord", "Word");
		AssignedSecretWords[(notification.RoomId, notification.RoundNumber)] = secretWord;
		AssignedDrawers[(notification.RoomId, notification.RoundNumber)] = drawerId;
		EventLog.Enqueue($"SecretWordAssigned:{notification.RoomId}:R{notification.RoundNumber}:{drawerId}");
		return Task.CompletedTask;
	}

	public Task NotifyDrawingReceivedAsync(
		Guid roomId,
		Guid drawerId,
		DrawingStroke stroke,
		CancellationToken ct = default)
	{
		EventLog.Enqueue($"DrawingReceived:{roomId}");
		return Task.CompletedTask;
	}

	public async Task NotifyGuessReceivedAsync(GuessReceivedNotification notification, CancellationToken ct = default)
	{
		if (OnNotifyGuessReceived is not null)
			await OnNotifyGuessReceived(notification, ct);

		EventLog.Enqueue($"GuessReceived:{notification.RoomId}:{notification.PlayerId}:{notification.IsCorrect}");
		GuessEvents.Add(notification);
	}

	public Task NotifyScoreUpdatedAsync(
		Guid roomId,
		IReadOnlyList<PlayerScore> scores,
		CancellationToken ct = default)
	{
		EventLog.Enqueue($"ScoreUpdated:{roomId}");
		ScoreEvents.Enqueue((roomId, scores));
		return Task.CompletedTask;
	}

	public async Task NotifyRoundEndedAsync(RoundEndedNotification notification, CancellationToken ct = default)
	{
		if (OnNotifyRoundEnded is not null)
			await OnNotifyRoundEnded(notification, ct);

		EventLog.Enqueue($"RoundEnded:{notification.RoomId}:R{notification.RoundNumber}");
		RoundEndedEvents.Add(notification);
	}

	public Task NotifyGameOverAsync(GameOverResult result, CancellationToken ct = default)
	{
		EventLog.Enqueue($"GameOver:{result.RoomId}");
		GameOverEvents.Add(result);
		return Task.CompletedTask;
	}

	private static string ExtractStringProperty(object target, params string[] candidateNames)
	{
		var type = target.GetType();
		foreach (var name in candidateNames)
		{
			var prop = type.GetProperty(name);
			if (prop?.GetValue(target) is string value && !string.IsNullOrWhiteSpace(value))
				return value;
		}
		throw new InvalidOperationException($"Could not read secret word property from {type.Name}.");
	}
}

internal sealed class FakeMatchEventPublisher : IMatchEventPublisher
{
	public ConcurrentBag<MatchCompletedEvent> PublishedEvents { get; } = [];

	public ValueTask PublishAsync(MatchCompletedEvent matchEvent, CancellationToken ct = default)
	{
		PublishedEvents.Add(matchEvent);
		return ValueTask.CompletedTask;
	}
}