using Microsoft.Extensions.Time.Testing;
using contracts;
using contracts.rooms;
using gameplay.implementation;
using Xunit;

namespace draw_and_guess.concurrency.tests;

public sealed class GameServiceConcurrencyTests
{
	private static readonly TimeSpan RoundDuration = TimeSpan.FromSeconds(60);

	private static (Guid RoomId, List<PlayerIdentity> Players) CreateRoomWithPlayers(
		FakeRoomService roomService,
		int playerCount = 3,
		int initialHintCount = 0)
	{
		var roomId = Guid.NewGuid();
		var players = Enumerable.Range(1, playerCount)
			.Select(i => new PlayerIdentity(Guid.NewGuid(), $"player_{i}"))
			.ToList();

		var snapshot = new RoomSnapshot(
			RoomId: roomId,
			Name: "concurrency-test-room",
			HostId: players[0].UserId,
			MaxPlayers: playerCount,
			Players: players.Select(p => new RoomPlayer(p.UserId, p.Username)).ToList(),
			IsPlaying: false,
			InitialHintCount: initialHintCount);

		roomService.SeedRoom(snapshot);
		return (roomId, players);
	}

	[Fact]
	public async Task SimultaneousCorrectGuesses_AwardsPointsOnceAndAdvancesRoundExactlyOnce()
	{
		// Arrange: Phòng 4 người (1 người vẽ + 3 người đoán cùng gửi đáp án đúng một lúc)
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 4);
		await sut.StartGameAsync(roomId, players[0].UserId);

		var drawerId = notifier.AssignedDrawers[(roomId, 1)];
		var secretWord = notifier.AssignedSecretWords[(roomId, 1)];
		var guessers = players.Where(p => p.UserId != drawerId).ToList();

		var startBarrier = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		// Act: Toàn bộ guesser gửi đáp án đúng đồng thời
		var guessTasks = guessers.Select(async g =>
		{
			await startBarrier.Task;
			await sut.SubmitGuessAsync(roomId, g.UserId, secretWord);
		}).ToArray();

		startBarrier.SetResult();
		await Task.WhenAll(guessTasks);

		// Assert:
		// 1. Mỗi guesser được ghi nhận đoán đúng đúng 1 lần
		Assert.Equal(guessers.Count, notifier.GuessEvents.Count(e => e.IsCorrect));

		// 2. Vòng 1 chỉ kết thúc đúng 1 lần và chuyển sang vòng 2 đúng 1 lần
		Assert.Single(notifier.RoundEndedEvents, e => e.RoundNumber == 1);
		Assert.Single(notifier.RoundStartedEvents, e => e.RoundNumber == 2);

		// 3. Điểm số cuối cùng của từng người chơi là duy nhất và dương
		var latestScores = notifier.ScoreEvents.Last().Scores;
		foreach (var p in players)
		{
			var playerScore = latestScores.Single(s => s.UserId == p.UserId);
			Assert.True(playerScore.Score > 0);
		}
	}

	[Fact]
	public async Task SamePlayerConcurrentDuplicateGuesses_AwardsPointsOnlyOnce()
	{
		// Arrange: 1 người đoán spam 15 request đoán đúng giống hệt nhau cùng thời điểm
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3);
		await sut.StartGameAsync(roomId, players[0].UserId);

		var drawerId = notifier.AssignedDrawers[(roomId, 1)];
		var secretWord = notifier.AssignedSecretWords[(roomId, 1)];
		var spamGuesser = players.First(p => p.UserId != drawerId);

		var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		// Act
		var tasks = Enumerable.Range(0, 15).Select(async _ =>
		{
			await gate.Task;
			try
			{
				await sut.SubmitGuessAsync(roomId, spamGuesser.UserId, secretWord);
				return true;
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}).ToArray();

		gate.SetResult();
		var results = await Task.WhenAll(tasks);

		// Assert: Chỉ duy nhất 1 request thành công, 14 request còn lại bị từ chối
		Assert.Equal(1, results.Count(ok => ok));
		Assert.Single(notifier.GuessEvents, e => e.SenderId == spamGuesser.UserId && e.IsCorrect);
	}

	[Fact]
	public async Task TimeoutAndFinalGuessRace_CompletesRoundAndEmitsMatchEventExactlyOnce()
	{
		// Arrange: Tua đến vòng cuối cùng, sau đó cho timer hết giờ đua trực diện với người đoán cuối
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3);
		await sut.StartGameAsync(roomId, players[0].UserId);

		var totalRounds = notifier.GameStartedEvents.Single().TotalRounds;

		// Cho các vòng trước vòng cuối hết giờ tự động
		for (var r = 1; r < totalRounds; r++)
		{
			fakeTime.Advance(RoundDuration);
			await WaitUntilAsync(() => notifier.AssignedSecretWords.ContainsKey((roomId, r + 1)));
		}

		// Đang ở vòng cuối: 1 người đoán trước để chỉ còn lại 1 người đoán cuối cùng
		var finalDrawerId = notifier.AssignedDrawers[(roomId, totalRounds)];
		var finalSecretWord = notifier.AssignedSecretWords[(roomId, totalRounds)];
		var guessers = players.Where(p => p.UserId != finalDrawerId).ToList();

		await sut.SubmitGuessAsync(roomId, guessers[0].UserId, finalSecretWord);

		// Act: Kích hoạt timeout của vòng cuối đồng thời với cú đoán của guessers[1]
		var raceGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		var timeoutTask = Task.Run(async () =>
		{
			await raceGate.Task;
			fakeTime.Advance(RoundDuration);
		});

		var finalGuessTask = Task.Run(async () =>
		{
			await raceGate.Task;
			try
			{
				await sut.SubmitGuessAsync(roomId, guessers[1].UserId, finalSecretWord);
			}
			catch (InvalidOperationException)
			{
				// Hợp lệ nếu nhánh timeout thắng trước và trận đấu đã kết thúc
			}
		});

		raceGate.SetResult();
		await Task.WhenAll(timeoutTask, finalGuessTask);
		await WaitUntilAsync(() => notifier.GameOverEvents.Count == 1);

		// Assert: Vòng cuối kết thúc đúng 1 lần, GameOver và MatchCompletedEvent phát đúng 1 lần
		Assert.Equal(1, notifier.RoundEndedEvents.Count(e => e.RoundNumber == totalRounds));
		Assert.Single(notifier.GameOverEvents);
		Assert.Single(publisher.PublishedEvents);
	}

	[Fact]
	public async Task StaleTimerCallbackFromPreviousRound_DoesNotEndCurrentRound()
	{
		// Arrange
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3);
		await sut.StartGameAsync(roomId, players[0].UserId);

		// Hoàn thành sớm Vòng 1 để chuyển sang Vòng 2
		var r1Drawer = notifier.AssignedDrawers[(roomId, 1)];
		var r1Word = notifier.AssignedSecretWords[(roomId, 1)];
		foreach (var g in players.Where(p => p.UserId != r1Drawer))
		{
			await sut.SubmitGuessAsync(roomId, g.UserId, r1Word);
		}

		Assert.Single(notifier.RoundStartedEvents, e => e.RoundNumber == 2);

		// Act: Giả lập callback timeout trễ nhịp của Vòng 1 gọi vào khi đang ở Vòng 2
		await sut.HandleRoundTimeoutAsync(roomId, notifier.GameStartedEvents.Single().MatchId, roundNumber: 1);

		// Assert: Vòng 2 vẫn nguyên vẹn, không bị kết thúc nhầm
		Assert.DoesNotContain(notifier.RoundEndedEvents, e => e.RoundNumber == 2);
		Assert.DoesNotContain(notifier.RoundStartedEvents, e => e.RoundNumber == 3);
	}

	[Fact]
	public async Task StaleTimerFromCompletedMatch_DoesNotEndRoundInRematch()
	{
		await using var timer = new RoundTimer(new FakeTimeProvider());
		using var sync = new GameSynchronizer();
		var rooms = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(rooms, notifier, publisher, timer, sync, RoundDuration);

		var (roomId, players) = CreateRoomWithPlayers(rooms);
		await sut.StartGameAsync(roomId, players[0].UserId);
		var firstMatch = notifier.GameStartedEvents.Single();
		for (var round = 1; round <= firstMatch.TotalRounds; round++)
			await sut.HandleRoundTimeoutAsync(roomId, firstMatch.MatchId, round);

		await sut.StartGameAsync(roomId, players[0].UserId);
		await sut.HandleRoundTimeoutAsync(roomId, firstMatch.MatchId, roundNumber: 1);

		Assert.Equal(firstMatch.TotalRounds, notifier.RoundEndedEvents.Count);
		Assert.Single(publisher.PublishedEvents);
		Assert.True(rooms.GetRoom(roomId)!.IsPlaying);
	}

	[Fact]
	public async Task ParallelRooms_SlowNotifierInRoomA_DoesNotBlockRoomB_AndKeepsRoomAOrder()
	{
		// Arrange
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		var (roomA, playersA) = CreateRoomWithPlayers(roomService, playerCount: 3);
		var (roomB, playersB) = CreateRoomWithPlayers(roomService, playerCount: 3);

		await sut.StartGameAsync(roomA, playersA[0].UserId);
		await sut.StartGameAsync(roomB, playersB[0].UserId);

		var roomARoundEndedEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var releaseRoomARoundEnded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		notifier.OnNotifyRoundEnded = async (notification, ct) =>
		{
			if (notification.RoomId == roomA && notification.RoundNumber == 1)
			{
				roomARoundEndedEntered.TrySetResult();
				await releaseRoomARoundEnded.Task.WaitAsync(ct);
			}
		};

		// Act: Cho Room A hết giờ Vòng 1 (sẽ bị kẹt ở I/O NotifyRoundEndedAsync)
		var matchA = notifier.GameStartedEvents.Single(e => e.RoomId == roomA);
		var roomATimeoutTask = sut.HandleRoundTimeoutAsync(roomA, matchA.MatchId, roundNumber: 1);
		await roomARoundEndedEntered.Task;

		// Room B phải đoán chữ bình thường mà không bị Room A chặn
		var drawerB = notifier.AssignedDrawers[(roomB, 1)];
		var guesserB = playersB.First(p => p.UserId != drawerB);
		await sut.SubmitGuessAsync(roomB, guesserB.UserId, "wrong-guess");

		Assert.Contains(notifier.GuessEvents, e => e.RoomId == roomB && e.SenderId == guesserB.UserId);

		// Thả Room A và kiểm tra thứ tự gói tin bên trong Room A
		releaseRoomARoundEnded.SetResult();
		await roomATimeoutTask;

		var roomAEvents = notifier.EventLog.Where(e => e.Contains(roomA.ToString())).ToList();
		var roundEndedIndex = roomAEvents.IndexOf($"RoundEnded:{roomA}:R1");
		var roundStarted2Index = roomAEvents.IndexOf($"RoundStarted:{roomA}:R2");

		Assert.True(roundEndedIndex >= 0 && roundStarted2Index > roundEndedIndex);
	}

	[Fact]
	public async Task DisposeRoundTimer_CancelsActiveRoomsCleanlyOnShutdown()
	{
		// Arrange
		var fakeTime = new FakeTimeProvider();
		var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(roomService, notifier, publisher, timer, sync, RoundDuration);

		for (var i = 0; i < 20; i++)
		{
			var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3);
			await sut.StartGameAsync(roomId, players[0].UserId);
		}

		// Act: Tắt server trước khi hết 60s
		await timer.DisposeAsync();
		fakeTime.Advance(TimeSpan.FromMinutes(5));
		await Task.Delay(20);

		// Assert: Không có bất kỳ RoundEnded nào nổ sau khi DisposeAsync
		Assert.Empty(notifier.RoundEndedEvents);
	}

	[Fact]
	public async Task ProgressiveHints_RevealsOneLetterEvery20SecondsUpToMaxThreeAndStops()
	{
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(
			roomService, notifier, publisher, timer, sync,
			roundDuration: TimeSpan.FromSeconds(100),
			timeProvider: fakeTime,
			wordPicker: _ => "ELEPHANT");

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3, initialHintCount: 1);
		await sut.StartGameAsync(roomId, players[0].UserId);

		var initialMask = notifier.RoundStartedEvents.Single().HintMask;
		Assert.Equal(1, CountRevealedLetters(initialMask));
		Assert.Empty(notifier.HintUpdatedEvents);

		// At 20s -> 2 revealed letters
		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await WaitUntilAsync(() => notifier.HintUpdatedEvents.Count == 1);
		var maskAt20 = notifier.HintUpdatedEvents.Single().HintMask;
		Assert.Equal(2, CountRevealedLetters(maskAt20));
		AssertPreservesRevealed(initialMask, maskAt20);

		// At 40s -> 3 revealed letters (hits cap of 3)
		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await WaitUntilAsync(() => notifier.HintUpdatedEvents.Count == 2);
		var maskAt40 = notifier.HintUpdatedEvents
			.OrderBy(e => CountRevealedLetters(e.HintMask))
			.Last().HintMask;
		Assert.Equal(3, CountRevealedLetters(maskAt40));
		AssertPreservesRevealed(maskAt20, maskAt40);

		// At 60s and 80s -> still capped at 3, no further HintUpdated notifications
		fakeTime.Advance(TimeSpan.FromSeconds(40));
		await Task.Delay(30);
		Assert.Equal(2, notifier.HintUpdatedEvents.Count);
	}

	[Fact]
	public async Task ProgressiveHints_ShortWordsRespectCapsAndEarlyRoundEndCancelsPendingHints()
	{
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		using var sync = new GameSynchronizer();

		var roomService = new FakeRoomService();
		var notifier = new FakeGameNotifier();
		var publisher = new FakeMatchEventPublisher();
		var sut = new GameService(
			roomService, notifier, publisher, timer, sync,
			roundDuration: TimeSpan.FromSeconds(80),
			timeProvider: fakeTime,
			wordPicker: round => round switch { 1 => "CAT", 2 => "OK", _ => "A" });

		var (roomId, players) = CreateRoomWithPlayers(roomService, playerCount: 3, initialHintCount: 0);
		await sut.StartGameAsync(roomId, players[0].UserId);

		// Round 1 ("CAT", length 3 -> max 2/3): 0 at start, 1 at 20s, 2 at 40s, no 3rd at 60s
		Assert.Equal(0, CountRevealedLetters(notifier.RoundStartedEvents.Single(r => r.RoundNumber == 1).HintMask));

		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await WaitUntilAsync(() => notifier.HintUpdatedEvents.Count(h => h.RoundNumber == 1) == 1);
		Assert.Equal(1, CountRevealedLetters(notifier.HintUpdatedEvents.Single(h => h.RoundNumber == 1).HintMask));

		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await WaitUntilAsync(() => notifier.HintUpdatedEvents.Count(h => h.RoundNumber == 1) == 2);
		Assert.Equal(2, notifier.HintUpdatedEvents.Where(h => h.RoundNumber == 1).Max(h => CountRevealedLetters(h.HintMask)));

		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await Task.Delay(30);
		Assert.Equal(2, notifier.HintUpdatedEvents.Count(h => h.RoundNumber == 1));

		// End Round 1 early by guesses -> Round 2 ("OK", length 2 -> max 1/2)
		var r1Drawer = notifier.AssignedDrawers[(roomId, 1)];
		foreach (var g in players.Where(p => p.UserId != r1Drawer))
			await sut.SubmitGuessAsync(roomId, g.UserId, "CAT");

		Assert.Equal(0, CountRevealedLetters(notifier.RoundStartedEvents.Single(r => r.RoundNumber == 2).HintMask));
		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await WaitUntilAsync(() => notifier.HintUpdatedEvents.Count(h => h.RoundNumber == 2) == 1);
		Assert.Equal(1, CountRevealedLetters(notifier.HintUpdatedEvents.Single(h => h.RoundNumber == 2).HintMask));

		// 40s in Round 2 -> still capped at 1/2
		fakeTime.Advance(TimeSpan.FromSeconds(20));
		await Task.Delay(30);
		Assert.Equal(1, notifier.HintUpdatedEvents.Count(h => h.RoundNumber == 2));

		// End Round 2 -> Round 3 ("A", length 1 -> max 0/1)
		var r2Drawer = notifier.AssignedDrawers[(roomId, 2)];
		foreach (var g in players.Where(p => p.UserId != r2Drawer))
			await sut.SubmitGuessAsync(roomId, g.UserId, "OK");

		Assert.Equal("_", notifier.RoundStartedEvents.Single(r => r.RoundNumber == 3).HintMask);
		fakeTime.Advance(TimeSpan.FromSeconds(40));
		await Task.Delay(30);
		Assert.DoesNotContain(notifier.HintUpdatedEvents, h => h.RoundNumber == 3);
	}

	[Fact]
	public async Task RoundTimer_ConcurrentStartAndCancelWithHints_DoesNotThrowObjectDisposed()
	{
		var fakeTime = new FakeTimeProvider();
		await using var timer = new RoundTimer(fakeTime);
		var roomId = Guid.NewGuid();

		var workers = Enumerable.Range(0, 8).Select(worker => Task.Run(() =>
		{
			for (var i = 1; i <= 50; i++)
			{
				timer.StartRoundTimer(
					roomId,
					i,
					TimeSpan.FromSeconds(60),
					(_, _, _) => Task.CompletedTask,
					TimeSpan.FromSeconds(20),
					(_, _, _) => Task.CompletedTask);
				if ((i + worker) % 2 == 0)
					timer.CancelRoomTimer(roomId);
			}
		})).ToArray();

		await Task.WhenAll(workers);
		timer.CancelRoomTimer(roomId);
	}

	private static int CountRevealedLetters(string hintMask)
		=> hintMask.Count(c => !char.IsWhiteSpace(c) && c != '_');

	private static void AssertPreservesRevealed(string earlierMask, string laterMask)
	{
		Assert.Equal(earlierMask.Length, laterMask.Length);
		for (var i = 0; i < earlierMask.Length; i++)
		{
			if (!char.IsWhiteSpace(earlierMask[i]) && earlierMask[i] != '_')
				Assert.Equal(earlierMask[i], laterMask[i]);
		}
	}

	private static async Task WaitUntilAsync(Func<bool> predicate, int timeoutMs = 2000)
	{
		var deadline = Environment.TickCount64 + timeoutMs;
		while (!predicate())
		{
			if (Environment.TickCount64 > deadline)
				throw new TimeoutException("Condition was not met within the expected time.");
			await Task.Delay(5);
		}
	}
}