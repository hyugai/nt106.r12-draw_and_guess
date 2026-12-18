using contracts;
using contracts.history;
using contracts.rooms;
using gameplay;
using contracts.gameplay;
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
        => CreateSut(null, players);

    private static (IGameService Service, FakeRoomService Rooms, FakeGameNotifier Notifier, FakeMatchEventPublisher Publisher)
        CreateSut(int? roundCount, params RoomPlayer[] players)
        => CreateSut(roundCount, initialHintCount: 0, players);

    private static (IGameService Service, FakeRoomService Rooms, FakeGameNotifier Notifier, FakeMatchEventPublisher Publisher)
        CreateSut(int? roundCount, int initialHintCount, params RoomPlayer[] players)
        => CreateSut(roundCount, initialHintCount, WordLanguage.English, players);

    private static (IGameService Service, FakeRoomService Rooms, FakeGameNotifier Notifier, FakeMatchEventPublisher Publisher)
        CreateSut(int? roundCount, int initialHintCount, WordLanguage wordLanguage, params RoomPlayer[] players)
        => CreateSut(roundCount, initialHintCount, wordLanguage, wordPicker: null, players);

    private static (IGameService Service, FakeRoomService Rooms, FakeGameNotifier Notifier, FakeMatchEventPublisher Publisher)
        CreateSut(int? roundCount, int initialHintCount, WordLanguage wordLanguage, Func<int, string>? wordPicker, params RoomPlayer[] players)
    {
        var rooms = new FakeRoomService(new RoomSnapshot(
            RoomId,
            "room-1",
            Host.UserId,
            8,
            players,
            IsPlaying: false,
            RoundCount: roundCount,
            InitialHintCount: initialHintCount,
            WordLanguage: wordLanguage));
        var notifier = new FakeGameNotifier();
        var publisher = new FakeMatchEventPublisher();

        var services = new ServiceCollection();
        services.AddSingleton<IRoomService>(rooms);
        services.AddSingleton<IGameNotifier>(notifier);
        services.AddSingleton<IMatchEventPublisher>(publisher);
        if (wordPicker is not null)
        {
            services.AddSingleton<IGameService>(sp => new gameplay.implementation.GameService(
                sp.GetRequiredService<IRoomService>(),
                sp.GetRequiredService<IGameNotifier>(),
                sp.GetRequiredService<IMatchEventPublisher>(),
                sp.GetRequiredService<gameplay.implementation.IRoundTimer>(),
                sp.GetRequiredService<gameplay.implementation.IGameSynchronizer>(),
                wordPicker: wordPicker));
        }
        services.AddGameplayModule();

        var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IGameService>();
        return (service, rooms, notifier, publisher);
    }

    [Fact]
    public async Task StartGameAsync_RejectsFewerThanThreePlayers()
    {
        var (sut, rooms, _, _) = CreateSut(Host, Player2);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.StartGameAsync(RoomId, Host.UserId));
        Assert.False(rooms.GetRoom(RoomId)!.IsPlaying);
    }

    [Fact]
    public async Task StartGameAsync_VietnameseWordLanguage_PicksVietnameseWordAndAcceptsLowercaseGuess()
    {
        var (sut, _, notifier, _) = CreateSut(null, 0, WordLanguage.Vietnamese, Host, Player2, Player3);

        await sut.StartGameAsync(RoomId, Host.UserId);

        var secret = notifier.SecretWords.Single().Payload.SecretWord;
        Assert.Contains(secret, gameplay.implementation.WordBank.GetWords(WordLanguage.Vietnamese));
        await sut.SubmitRoundGuessAsync(RoomId, Player2.UserId, notifier.GameStarted[0].MatchId, 1, secret.ToLowerInvariant());
        Assert.True(notifier.Guesses.Single().IsCorrect);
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
        var (sut, rooms, notifier, publisher) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        Assert.True(rooms.GetRoom(RoomId)!.IsPlaying);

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
        Assert.False(rooms.GetRoom(RoomId)!.IsPlaying);
        await sut.StartGameAsync(RoomId, Host.UserId);
        Assert.Equal(2, notifier.GameStarted.Count);
    }

    [Fact]
    public async Task HandleRoundTimeoutAsync_AdvancesRoundAndIgnoresStaleRoundNumber()
    {
        var (sut, _, notifier, _) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);

        var internalService = Assert.IsAssignableFrom<gameplay.implementation.GameService>(sut);
        await internalService.HandleRoundTimeoutAsync(RoomId, notifier.GameStarted.Single().MatchId, roundNumber: 99);
        Assert.Single(notifier.RoundStarted);

        await internalService.HandleRoundTimeoutAsync(RoomId, notifier.GameStarted.Single().MatchId, roundNumber: 1);
        Assert.Single(notifier.RoundEnded);
        Assert.Equal(2, notifier.RoundStarted.Count);
        Assert.Equal(Player2.UserId, notifier.RoundStarted[1].DrawerId);
    }

    [Fact]
    public async Task SingleRoundMatch_AppliesCanvasActionsAndPublishesOnceAfterFourCorrectGuesses()
    {
        var player4 = new RoomPlayer(Guid.NewGuid(), "dave");
        var player5 = new RoomPlayer(Guid.NewGuid(), "eve");
        var (sut, rooms, notifier, publisher) = CreateSut(1, Host, Player2, Player3, player4, player5);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var match = Assert.Single(notifier.GameStarted);
        Assert.Equal(1, match.TotalRounds);

        var pen = new CanvasAction(CanvasActionKind.Draw, CanvasTool.Pen, [new(0.1f, 0.2f)], "#112233", 4);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => sut.SubmitCanvasActionAsync(RoomId, Player2.UserId, match.MatchId, 1, pen));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.SubmitCanvasActionAsync(RoomId, Host.UserId, match.MatchId, 2, pen));

        var actions = new CanvasAction[]
        {
            pen,
            pen with { Tool = CanvasTool.Line, Points = [new(0.1f, 0.2f), new(0.4f, 0.5f)] },
            pen with { Tool = CanvasTool.Rectangle, Points = [new(0.2f, 0.2f), new(0.6f, 0.6f)] },
            pen with { Tool = CanvasTool.Ellipse, Points = [new(0.2f, 0.2f), new(0.6f, 0.6f)] },
            pen with { Tool = CanvasTool.Fill },
            new(CanvasActionKind.Undo),
            new(CanvasActionKind.Clear)
        };
        foreach (var action in actions)
            await sut.SubmitCanvasActionAsync(RoomId, Host.UserId, match.MatchId, 1, action);

        Assert.Equal(Enumerable.Range(1, actions.Length), notifier.CanvasEvents.Select(e => e.Sequence));
        Assert.Equal(actions.Select(action => action.Kind), notifier.CanvasEvents.Select(e => e.Action.Kind));
        Assert.Equal(actions.Select(action => action.Tool), notifier.CanvasEvents.Select(e => e.Action.Tool));

        var secret = Assert.Single(notifier.SecretWords).Payload.SecretWord;
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.SubmitRoundGuessAsync(RoomId, Player2.UserId, match.MatchId, 2, secret));
        foreach (var player in new[] { Player2, Player3, player4, player5 })
            await sut.SubmitRoundGuessAsync(RoomId, player.UserId, match.MatchId, 1, secret);

        Assert.Single(notifier.RoundStarted);
        Assert.Single(notifier.GameOver);
        Assert.Equal(match.MatchId, Assert.Single(publisher.Events).MatchId);
        Assert.False(rooms.GetRoom(RoomId)!.IsPlaying);
    }

    [Fact]
    public async Task LeavingTwoPlayers_CancelsAndNeverPublishesACompletedMatch()
    {
        var (sut, rooms, notifier, publisher) = CreateSut(Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var match = Assert.Single(notifier.GameStarted);

        await sut.LeaveRoomAsync(RoomId, Player3.UserId, "previous-connection");
        Assert.Empty(notifier.CancelledMatches);
        Assert.Equal(3, rooms.GetRoom(RoomId)!.Players.Count);

        await sut.LeaveRoomAsync(RoomId, Player3.UserId, Player3.UserId.ToString());
        await Assert.IsType<gameplay.implementation.GameService>(sut)
            .HandleRoundTimeoutAsync(RoomId, match.MatchId, 1);

        Assert.Equal(match.MatchId, Assert.Single(notifier.CancelledMatches).MatchId);
        Assert.Empty(notifier.GameOver);
        Assert.Empty(publisher.Events);
        var room = rooms.GetRoom(RoomId)!;
        Assert.False(room.IsPlaying);
        Assert.Equal(2, room.Players.Count);
        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.StartGameAsync(RoomId, Host.UserId));
    }

    [Fact]
    public async Task DrawerLeavesWithThreePlayers_ClosesRoundAndRotatesToRemainingDrawer()
    {
        var player4 = new RoomPlayer(Guid.NewGuid(), "dave");
        var (sut, rooms, notifier, publisher) = CreateSut(2, Host, Player2, Player3, player4);
        await sut.StartGameAsync(RoomId, Host.UserId);

        await sut.LeaveRoomAsync(RoomId, Host.UserId, Host.UserId.ToString());

        Assert.Empty(notifier.CancelledMatches);
        Assert.Single(notifier.RoundEnded);
        Assert.Equal(Player2.UserId, notifier.RoundStarted.Last().DrawerId);
        Assert.Equal(2, notifier.RoundStarted.Last().RoundNumber);
        Assert.True(rooms.GetRoom(RoomId)!.IsPlaying);
        Assert.Empty(publisher.Events);
    }

    [Fact]
    public async Task FinalGuessRacingDeparture_ProducesExactlyOneOutcome()
    {
        var (sut, _, notifier, publisher) = CreateSut(1, Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);
        var match = Assert.Single(notifier.GameStarted);
        var secret = Assert.Single(notifier.SecretWords).Payload.SecretWord;
        await sut.SubmitRoundGuessAsync(RoomId, Player2.UserId, match.MatchId, 1, secret);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var guess = Task.Run(async () =>
        {
            await start.Task;
            try { await sut.SubmitRoundGuessAsync(RoomId, Player3.UserId, match.MatchId, 1, secret); }
            catch (InvalidOperationException) { } // Leaving removes the match if it wins the race.
        });
        var departure = Task.Run(async () =>
        {
            await start.Task;
            await sut.LeaveRoomAsync(RoomId, Player3.UserId, Player3.UserId.ToString());
        });
        start.SetResult();
        await Task.WhenAll(guess, departure);

        Assert.Equal(1, notifier.GameOver.Count + notifier.CancelledMatches.Count);
        Assert.Equal(notifier.GameOver.Count, publisher.Events.Count);
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("A", 0)]
    [InlineData("OK", 1)]
    [InlineData("CAT", 2)]
    [InlineData("TREE", 3)]
    [InlineData("APPLE", 3)]
    [InlineData("ICE CREAM", 3)]
    public void RoundEngine_CalculateMaxRevealedHints_FollowsShortWordAndMaxThreeRules(string word, int expectedMax)
    {
        Assert.Equal(expectedMax, gameplay.implementation.RoundEngine.CalculateMaxRevealedHints(word));
    }

    [Theory]
    [InlineData("A", 3, 0)]
    [InlineData("OK", 3, 1)]
    [InlineData("CAT", 3, 2)]
    [InlineData("TREE", 3, 3)]
    public void RoomMatchState_ShortWordsCapInitialHintsAndBlockFurtherReveals(string word, int initialHintCount, int expectedRevealed)
    {
        var state = new gameplay.implementation.RoomMatchState(
            RoomId,
            [Host, Player2, Player3],
            roundCount: 1,
            initialHintCount: initialHintCount,
            wordPicker: _ => word);

        Assert.Equal(expectedRevealed, state.HintMask.Count(c => !char.IsWhiteSpace(c) && c != '_'));
        Assert.False(state.HasMoreHintsToReveal);
        Assert.False(state.TryRevealNextHint());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task StartGameAsync_RevealsConfiguredInitialHintCount(int initialHintCount)
    {
        var (sut, _, notifier, _) = CreateSut(roundCount: 1, initialHintCount: initialHintCount, WordLanguage.English, _ => "ELEPHANT", Host, Player2, Player3);

        await sut.StartGameAsync(RoomId, Host.UserId);

        var round = Assert.Single(notifier.RoundStarted);
        var revealedCount = round.HintMask.Count(c => !char.IsWhiteSpace(c) && c != '_');
        Assert.Equal(initialHintCount, revealedCount);
    }

    [Fact]
    public async Task HandleHintTickAsync_RevealsUpToThreeLettersAndIgnoresStaleRound()
    {
        var (sut, _, notifier, _) = CreateSut(roundCount: 2, initialHintCount: 1, WordLanguage.English, _ => "ELEPHANT", Host, Player2, Player3);
        await sut.StartGameAsync(RoomId, Host.UserId);

        var internalService = Assert.IsAssignableFrom<gameplay.implementation.GameService>(sut);
        var matchId = notifier.GameStarted.Single().MatchId;

        // Stale round number is ignored
        await internalService.HandleHintTickAsync(RoomId, matchId, roundNumber: 99);
        Assert.Empty(notifier.HintUpdates);

        // First tick: 1 -> 2 revealed
        await internalService.HandleHintTickAsync(RoomId, matchId, roundNumber: 1);
        Assert.Single(notifier.HintUpdates);
        Assert.Equal(2, notifier.HintUpdates[0].HintMask.Count(c => !char.IsWhiteSpace(c) && c != '_'));

        // Second tick: 2 -> 3 revealed (cap)
        await internalService.HandleHintTickAsync(RoomId, matchId, roundNumber: 1);
        Assert.Equal(2, notifier.HintUpdates.Count);
        Assert.Equal(3, notifier.HintUpdates[1].HintMask.Count(c => !char.IsWhiteSpace(c) && c != '_'));

        // Third tick: already at max 3 -> no further notification
        await internalService.HandleHintTickAsync(RoomId, matchId, roundNumber: 1);
        Assert.Equal(2, notifier.HintUpdates.Count);
    }

    [Theory]
    [InlineData(WordLanguage.English)]
    [InlineData(WordLanguage.Vietnamese)]
    public void WordBank_LoadsUniqueNormalizedWords(WordLanguage language)
    {
        var words = gameplay.implementation.WordBank.GetWords(language);

        Assert.True(words.Count >= 500, $"Expected >= 500 words for {language}, got {words.Count}.");
        Assert.Equal(words.Count, words.Distinct(StringComparer.Ordinal).Count());
        Assert.All(words, word =>
        {
            Assert.False(string.IsNullOrWhiteSpace(word));
            Assert.Equal(word.Normalize(System.Text.NormalizationForm.FormC).Trim().ToUpperInvariant(), word);
            Assert.False(word.Contains(' '), $"Expected single-word noun for {language}, got '{word}'.");
            Assert.True(word.Length is >= 2 and <= 9, $"Expected length 2..9 for {language}, got '{word}' ({word.Length}).");
        });
    }

    [Theory]
    [InlineData(WordLanguage.English)]
    [InlineData(WordLanguage.Vietnamese)]
    public void WordBank_PickWord_DoesNotRepeatWithinUsedSet(WordLanguage language)
    {
        var usedWords = new HashSet<string>(StringComparer.Ordinal);
        var picked = new List<string>(500);

        for (var i = 0; i < 500; i++)
            picked.Add(gameplay.implementation.WordBank.PickWord(language, usedWords));

        Assert.Equal(500, picked.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(500, usedWords.Count);
    }

    [Fact]
    public void WordBank_EnglishAndVietnamese_HaveZeroOverlap()
    {
        var en = gameplay.implementation.WordBank.GetWords(WordLanguage.English);
        var vi = gameplay.implementation.WordBank.GetWords(WordLanguage.Vietnamese);
        var overlap = en.Intersect(vi, StringComparer.Ordinal).ToArray();
        Assert.Empty(overlap);
    }

    [Theory]
    [InlineData(WordLanguage.English)]
    [InlineData(WordLanguage.Vietnamese)]
    public void RoomMatchState_DoesNotRepeatWordsAcrossRoundsInSameMatch(WordLanguage language)
    {
        const int rounds = 25;
        var state = new gameplay.implementation.RoomMatchState(
            RoomId,
            [Host, Player2, Player3],
            roundCount: rounds,
            wordLanguage: language);

        var pickedWords = new List<string>(rounds) { state.SecretWord };
        while (state.TryAdvanceOrComplete(out _, out _))
            pickedWords.Add(state.SecretWord);

        Assert.Equal(rounds, pickedWords.Count);
        Assert.Equal(rounds, pickedWords.Distinct(StringComparer.Ordinal).Count());
    }

    private sealed class FakeRoomService(RoomSnapshot snapshot) : IRoomService
    {
        private RoomSnapshot room = snapshot;

        public RoomSnapshot SetPlayingState(Guid roomId, Guid userId, bool isPlaying, int minimumPlayers = 0)
        {
            if (room.HostId != userId)
                throw new UnauthorizedAccessException();
            if (isPlaying && room.Players.Count < minimumPlayers)
                throw new InvalidOperationException();

            return room = room with { IsPlaying = isPlaying };
        }

        public void EndMatch(Guid roomId) => room = room with { IsPlaying = false };
        public RoomSnapshot? HandleDisconnect(string connectionId) => null;
        public string? GetConnectionId(Guid roomId, Guid userId)
            => room.RoomId == roomId && room.Players.Any(player => player.UserId == userId) ? userId.ToString() : null;
        public Guid? GetRoomIdForConnection(string connectionId) => null;

        public RoomSnapshot CreateRoom(CreateRoomRequest request, PlayerIdentity player, string connectionId) => room;
        public RoomSnapshot JoinRoom(Guid roomId, PlayerIdentity player, string connectionId) => room;
        public RoomSnapshot? GetRoom(Guid roomId) => roomId == room.RoomId ? room : null;
        public IReadOnlyList<RoomSnapshot> GetRooms() => [room];
        public void LeaveRoom(Guid roomId, Guid userId, string connectionId)
            => TryLeaveRoom(roomId, userId, connectionId);

        public bool TryLeaveRoom(Guid roomId, Guid userId, string connectionId)
        {
            if (GetConnectionId(roomId, userId) != connectionId)
                return false;

            room = room with { Players = room.Players.Where(player => player.UserId != userId).ToArray() };
            return true;
        }
    }

    private sealed class FakeGameNotifier : IGameNotifier
    {
        public List<GameStartedNotification> GameStarted { get; } = [];
        public List<RoundStartedNotification> RoundStarted { get; } = [];
        public List<(Guid DrawerId, SecretWordAssignedNotification Payload)> SecretWords { get; } = [];
        public List<HintUpdatedNotification> HintUpdates { get; } = [];
        public List<(Guid RoomId, Guid DrawerId, DrawingStroke Stroke)> Drawings { get; } = [];
        public List<GuessReceivedNotification> Guesses { get; } = [];
        public List<(Guid RoomId, IReadOnlyList<PlayerScore> Scores)> ScoreUpdates { get; } = [];
        public List<RoundEndedNotification> RoundEnded { get; } = [];
        public List<GameOverResult> GameOver { get; } = [];

        public List<CanvasActionApplied> CanvasEvents { get; } = [];
        public List<MatchCancelledNotification> CancelledMatches { get; } = [];

        public Task NotifyCanvasActionAsync(CanvasActionApplied notification)
        {
            CanvasEvents.Add(notification);
            return Task.CompletedTask;
        }

        public Task NotifyMatchCancelledAsync(MatchCancelledNotification notification)
        {
            CancelledMatches.Add(notification);
            return Task.CompletedTask;
        }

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

        public Task NotifyHintUpdatedAsync(HintUpdatedNotification notification, CancellationToken ct = default)
        {
            HintUpdates.Add(notification);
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
