using draw_and_guess.contracts;
using draw_and_guess.contracts.history;
using draw_and_guess.contracts.rooms;
using draw_and_guess.gameplay;
using drawandguess.contracts.gameplay;
using Microsoft.Extensions.DependencyInjection;

namespace gameplay.tests;

public sealed class GameplayServiceTests
{
    private static readonly Guid RoomId = Guid.NewGuid();
    private static readonly RoomPlayer Host = new(Guid.NewGuid(), "alice");
    private static readonly RoomPlayer Player2 = new(Guid.NewGuid(), "bob");
    private static readonly RoomPlayer Player3 = new(Guid.NewGuid(), "charlie");

    private static (IGameService Service, FakeRoomService Rooms, FakeGameNotifier Notifier, FakeMatchEventPublisher Publisher)
        CreateSut(params RoomPlayer[] players)
    {
        var rooms = new FakeRoomService(new RoomSnapshot(
            RoomId,
            "room-1",
            Host.UserId,
            8,
            players,
            IsPlaying: false));
        var notifier = new FakeGameNotifier();
        var publisher = new FakeMatchEventPublisher();

        var services = new ServiceCollection();
        services.AddSingleton<IRoomService>(rooms);
        services.AddSingleton<IGameNotifier>(notifier);
        services.AddSingleton<IMatchEventPublisher>(publisher);
        services.AddGameplayModule();

        var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IGameService>();
        return (service, rooms, notifier, publisher);
    }

    [Fact]
    public async Task StartGameAsync_RejectsFewerThanThreePlayers()
    {
        var (sut, _, _, _) = CreateSut(Host, Player2);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.StartGameAsync(RoomId, Host.UserId));
    }

    [Fact]
    public async Task StartGameAsync_RejectsNonHostCaller()
    {
        var (sut, _, _, _) = CreateSut(Host, Player2, Player3);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => sut.StartGameAsync(RoomId, Player2.UserId));
    }

    [Fact]
    public async Task StartGameAsync_NotifiesStartAndSendsSecretWordOnlyToDrawer()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);

        await sut.StartGameAsync(RoomId, Host.UserId);

        Assert.Single(notifier.GameStarted);
        Assert.Single(notifier.RoundStarted);
        Assert.Single(notifier.SecretWords);

        var round = notifier.RoundStarted[0];
        var (drawerId, secret) = notifier.SecretWords[0];

        Assert.Equal(Host.UserId, round.DrawerId);
        Assert.Equal(Host.UserId, drawerId);
        Assert.False(string.IsNullOrWhiteSpace(secret.SecretWord));
        Assert.DoesNotContain(secret.SecretWord, round.HintMask, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SubmitDrawingAsync_RejectsNonDrawerAndAllowsDrawer()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var stroke = new DrawingStroke(new DrawingPoint(1, 2), new DrawingPoint(10, 20), "#000000", 4f);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => sut.SubmitDrawingAsync(RoomId, Player2.UserId, stroke));
        Assert.Empty(notifier.Drawings);

        await sut.SubmitDrawingAsync(RoomId, Host.UserId, stroke);
        Assert.Single(notifier.Drawings);
        Assert.Equal(stroke, notifier.Drawings[0].Stroke);
    }

    [Fact]
    public async Task SubmitGuessAsync_RejectsDrawerGuessing()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var secret = notifier.SecretWords[0].Payload.SecretWord;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.SubmitGuessAsync(RoomId, Host.UserId, secret));
    }

    [Fact]
    public async Task SubmitGuessAsync_IncorrectGuessAwardsNoPoints_CorrectGuessAwardsPointsWithoutLeakingWord()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var secret = notifier.SecretWords[0].Payload.SecretWord;

        await sut.SubmitGuessAsync(RoomId, Player2.UserId, "definitely-wrong-word");
        Assert.Single(notifier.Guesses);
        Assert.False(notifier.Guesses[0].IsCorrect);
        Assert.Empty(notifier.ScoreUpdates);

        await sut.SubmitGuessAsync(RoomId, Player2.UserId, secret.ToLowerInvariant());

        Assert.Equal(2, notifier.Guesses.Count);
        var correctGuessEvent = notifier.Guesses[1];
        Assert.True(correctGuessEvent.IsCorrect);
        Assert.DoesNotContain(secret, correctGuessEvent.Text, StringComparison.OrdinalIgnoreCase);

        Assert.Single(notifier.ScoreUpdates);
        var scores = notifier.ScoreUpdates[0].Scores;
        Assert.True(scores.Single(s => s.UserId == Player2.UserId).Score > 0);
        Assert.True(scores.Single(s => s.UserId == Host.UserId).Score > 0);
    }

    [Fact]
    public async Task SubmitGuessAsync_RejectsDuplicateCorrectGuessFromSamePlayer()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var secret = notifier.SecretWords[0].Payload.SecretWord;

        await sut.SubmitGuessAsync(RoomId, Player2.UserId, secret);
        int scoreAfterFirst = notifier.ScoreUpdates.Last().Scores.Single(s => s.UserId == Player2.UserId).Score;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.SubmitGuessAsync(RoomId, Player2.UserId, secret));

        Assert.Single(notifier.ScoreUpdates);
        Assert.Equal(scoreAfterFirst, notifier.ScoreUpdates[0].Scores.Single(s => s.UserId == Player2.UserId).Score);
    }

    [Fact]
    public async Task FullMatch_RotatesDrawersAndPublishesExactlyOneMatchCompletedEvent()
    {
        var (sut, _, notifier, publisher) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);

        var expectedDrawers = new[] { Host.UserId, Player2.UserId, Player3.UserId };
        for (int roundIdx = 0; roundIdx < expectedDrawers.Length; roundIdx++)
        {
            var currentRound = notifier.RoundStarted.Last();
            Assert.Equal(roundIdx + 1, currentRound.RoundNumber);
            Assert.Equal(expectedDrawers[roundIdx], currentRound.DrawerId);

            var secret = notifier.SecretWords.Last().Payload.SecretWord;
            var guessers = expectedDrawers.Where(id => id != currentRound.DrawerId).ToArray();
            foreach (var guesserId in guessers)
            {
                await sut.SubmitGuessAsync(RoomId, guesserId, secret);
            }
        }

        Assert.Equal(3, notifier.RoundEnded.Count);
        Assert.Single(notifier.GameOver);
        Assert.Single(publisher.Events);

        var completed = publisher.Events[0];
        Assert.Equal(RoomId, completed.RoomId);
        Assert.Equal(3, completed.Players.Count);
        Assert.All(completed.Players, p => Assert.True(p.FinalScore > 0));
    }

    [Fact]
    public async Task HandleRoundTimeoutAsync_AdvancesRoundAndIgnoresStaleRoundNumber()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);

        var internalService = Assert.IsAssignableFrom<draw_and_guess.gameplay.implementation.GameService>(sut);
        await internalService.HandleRoundTimeoutAsync(RoomId, roundNumber: 99);
        Assert.Single(notifier.RoundStarted);

        await internalService.HandleRoundTimeoutAsync(RoomId, roundNumber: 1);
        Assert.Single(notifier.RoundEnded);
        Assert.Equal(2, notifier.RoundStarted.Count);
        Assert.Equal(Player2.UserId, notifier.RoundStarted[1].DrawerId);
    }

    private sealed class FakeRoomService(RoomSnapshot room) : IRoomService
    {
        public RoomSnapshot CreateRoom(CreateRoomRequest request, PlayerIdentity player, string connectionId) => room;
        public RoomSnapshot JoinRoom(Guid roomId, PlayerIdentity player, string connectionId) => room;
        public RoomSnapshot? GetRoom(Guid roomId) => roomId == room.RoomId ? room : null;
        public IReadOnlyList<RoomSnapshot> GetRooms() => [room];
        public void LeaveRoom(Guid roomId, Guid userId, string connectionId) { }
    }

    private sealed class FakeGameNotifier : IGameNotifier
    {
        public List<GameStartedNotification> GameStarted { get; } = [];
        public List<RoundStartedNotification> RoundStarted { get; } = [];
        public List<(Guid DrawerId, SecretWordAssignedNotification Payload)> SecretWords { get; } = [];
        public List<(Guid RoomId, Guid DrawerId, DrawingStroke Stroke)> Drawings { get; } = [];
        public List<GuessReceivedNotification> Guesses { get; } = [];
        public List<(Guid RoomId, IReadOnlyList<PlayerScore> Scores)> ScoreUpdates { get; } = [];
        public List<RoundEndedNotification> RoundEnded { get; } = [];
        public List<GameOverResult> GameOver { get; } = [];

        public Task NotifyGameStartedAsync(GameStartedNotification notification, CancellationToken ct = default)
        {
            GameStarted.Add(notification);
            return Task.CompletedTask;
        }

        public Task NotifyRoundStartedAsync(RoundStartedNotification notification, CancellationToken ct = default)
        {
            RoundStarted.Add(notification);
            return Task.CompletedTask;
        }

        public Task NotifySecretWordAssignedAsync(Guid drawerId, SecretWordAssignedNotification notification, CancellationToken ct = default)
        {
            SecretWords.Add((drawerId, notification));
            return Task.CompletedTask;
        }

        public Task NotifyDrawingReceivedAsync(Guid roomId, Guid drawerId, DrawingStroke stroke, CancellationToken ct = default)
        {
            Drawings.Add((roomId, drawerId, stroke));
            return Task.CompletedTask;
        }

        public Task NotifyGuessReceivedAsync(GuessReceivedNotification notification, CancellationToken ct = default)
        {
            Guesses.Add(notification);
            return Task.CompletedTask;
        }

        public Task NotifyScoreUpdatedAsync(Guid roomId, IReadOnlyList<PlayerScore> scores, CancellationToken ct = default)
        {
            ScoreUpdates.Add((roomId, scores));
            return Task.CompletedTask;
        }

        public Task NotifyRoundEndedAsync(RoundEndedNotification notification, CancellationToken ct = default)
        {
            RoundEnded.Add(notification);
            return Task.CompletedTask;
        }

        public Task NotifyGameOverAsync(GameOverResult result, CancellationToken ct = default)
        {
            GameOver.Add(result);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeMatchEventPublisher : IMatchEventPublisher
    {
        public List<MatchCompletedEvent> Events { get; } = [];

        public ValueTask PublishAsync(MatchCompletedEvent match, CancellationToken ct = default)
        {
            Events.Add(match);
            return ValueTask.CompletedTask;
        }
    }
}
