using contracts.gameplay;
using contracts.history;
using contracts.rooms;
using System.Collections.Concurrent;

namespace draw_and_guess.gameplay.implementation;

internal sealed class GameService(
    IRoomService? roomService = null,
    IGameNotifier? notifier = null,
    IMatchEventPublisher? matchEventPublisher = null,
    IRoundTimer? roundTimer = null,
    IGameSynchronizer? synchronizer = null,
    TimeSpan? roundDuration = null) : IGameService
{
    private const int MinPlayersToStart = 3;
    private static readonly TimeSpan DefaultRoundDuration = TimeSpan.FromSeconds(60);

    private readonly ConcurrentDictionary<Guid, RoomMatchState> _matches = new();
    private readonly IGameSynchronizer _sync = synchronizer ?? new GameSynchronizer();
    private readonly TimeSpan _roundDuration = roundDuration ?? DefaultRoundDuration;

    public Task StartGameAsync(Guid roomId, Guid callerId, CancellationToken ct = default)
    {
        if (roomService is null)
            throw new InvalidOperationException("IRoomService is not registered.");

        return _sync.ExecuteRoomActionAsync(roomId, _ =>
        {
            var room = roomService.GetRoom(roomId)
                ?? throw new InvalidOperationException("Room not found.");

            if (room.HostId != callerId)
                throw new UnauthorizedAccessException("Only the host can start the game.");

            if (room.Players.Count < MinPlayersToStart)
                throw new InvalidOperationException($"At least {MinPlayersToStart} players are required to start.");

            var match = new RoomMatchState(roomId, room.Players.ToArray());
            if (!_matches.TryAdd(roomId, match))
                throw new InvalidOperationException("A match is already in progress in this room.");

            GameStartedNotification gameStarted;
            RoundStartedNotification roundStarted;
            Guid drawerId;
            SecretWordAssignedNotification secretWord;
            int initialRoundNumber;

            lock (match.SyncRoot)
            {
                gameStarted = new GameStartedNotification(match.MatchId, roomId, match.TotalRounds, match.SnapshotScores());
                roundStarted = match.CreateRoundStartedNotification();
                drawerId = match.CurrentDrawerId;
                secretWord = match.CreateSecretWordNotification();
                initialRoundNumber = match.RoundNumber;
            }

            roundTimer?.StartRoundTimer(roomId, initialRoundNumber, _roundDuration, HandleRoundTimeoutAsync);

            var postActions = new List<Func<CancellationToken, Task>>();
            if (notifier is not null)
            {
                postActions.Add(t => notifier.NotifyGameStartedAsync(gameStarted, t));
                postActions.Add(t => notifier.NotifyRoundStartedAsync(roundStarted, t));
                postActions.Add(t => notifier.NotifySecretWordAssignedAsync(drawerId, secretWord, t));
            }

            return ValueTask.FromResult<IReadOnlyList<Func<CancellationToken, Task>>>(postActions);
        }, ct);
    }

    public async Task SubmitDrawingAsync(Guid roomId, Guid callerId, DrawingStroke stroke, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stroke);
        if (!IsValidStroke(stroke))
            throw new ArgumentException("Invalid drawing stroke.", nameof(stroke));

        if (!_matches.TryGetValue(roomId, out var match))
            throw new InvalidOperationException("No active match in this room.");

        lock (match.SyncRoot)
        {
            if (match.IsCompleted)
                throw new InvalidOperationException("Match has already completed.");

            if (!match.IsParticipant(callerId) || match.CurrentDrawerId != callerId)
                throw new UnauthorizedAccessException("Only the current drawer can draw.");
        }

        if (notifier is not null)
            await notifier.NotifyDrawingReceivedAsync(roomId, callerId, stroke, ct);
    }

    public Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(guess) || guess.Trim().Length > 100)
            throw new ArgumentException("Guess must be between 1 and 100 characters.", nameof(guess));

        return _sync.ExecuteRoomActionAsync(roomId, _ =>
        {
            if (!_matches.TryGetValue(roomId, out var match))
                throw new InvalidOperationException("No active match in this room.");

            string trimmedGuess = guess.Trim();
            GuessReceivedNotification guessNotification;
            IReadOnlyList<PlayerScore>? updatedScores = null;
            RoundEndedNotification? roundEnded = null;
            RoundStartedNotification? nextRoundStarted = null;
            Guid nextDrawerId = Guid.Empty;
            SecretWordAssignedNotification? nextSecretWord = null;
            GameOverResult? gameOver = null;
            MatchCompletedEvent? completedEvent = null;

            lock (match.SyncRoot)
            {
                if (match.IsCompleted)
                    throw new InvalidOperationException("Match has already completed.");

                if (!match.IsParticipant(callerId))
                    throw new UnauthorizedAccessException("Caller is not a participant in this match.");

                if (match.CurrentDrawerId == callerId)
                    throw new InvalidOperationException("The current drawer cannot submit a guess.");

                if (match.GuessedPlayerIds.Contains(callerId))
                    throw new InvalidOperationException("Player has already guessed the word in this round.");

                var player = match.Players.First(p => p.UserId == callerId);
                bool isCorrect = string.Equals(
                    RoundEngine.NormalizeGuess(trimmedGuess),
                    match.SecretWord,
                    StringComparison.Ordinal);

                if (!isCorrect)
                {
                    guessNotification = new GuessReceivedNotification(roomId, callerId, player.Username, trimmedGuess, IsCorrect: false);
                }
                else
                {
                    int guessOrder = match.GuessedPlayerIds.Count;
                    match.GuessedPlayerIds.Add(callerId);
                    match.Scores[callerId] += ScoreCalculator.CalculateGuesserPoints(guessOrder);
                    match.Scores[match.CurrentDrawerId] += ScoreCalculator.DrawerPointsPerCorrectGuess;

                    updatedScores = match.SnapshotScores();
                    guessNotification = new GuessReceivedNotification(roomId, callerId, player.Username, "guessed the word!", IsCorrect: true);

                    if (match.GuessedPlayerIds.Count >= match.Players.Count - 1)
                    {
                        roundEnded = match.CreateRoundEndedNotification();
                        if (match.TryAdvanceOrComplete(out gameOver, out completedEvent))
                        {
                            nextRoundStarted = match.CreateRoundStartedNotification();
                            nextDrawerId = match.CurrentDrawerId;
                            nextSecretWord = match.CreateSecretWordNotification();
                            roundTimer?.StartRoundTimer(roomId, match.RoundNumber, _roundDuration, HandleRoundTimeoutAsync);
                        }
                        else
                        {
                            roundTimer?.CancelRoomTimer(roomId);
                            _matches.TryRemove(roomId, out var removedMatch);
                            _sync.RemoveRoom(roomId);
                        }
                    }
                }
            }

            var postActions = new List<Func<CancellationToken, Task>>();
            if (notifier is not null)
            {
                postActions.Add(t => notifier.NotifyGuessReceivedAsync(guessNotification, t));
                if (updatedScores is not null)
                    postActions.Add(t => notifier.NotifyScoreUpdatedAsync(roomId, updatedScores, t));
            }

            EnqueueRoundTransitionActions(
                postActions,
                roundEnded,
                nextRoundStarted,
                nextDrawerId,
                nextSecretWord,
                gameOver,
                completedEvent);

            return ValueTask.FromResult<IReadOnlyList<Func<CancellationToken, Task>>>(postActions);
        }, ct);
    }

    internal Task HandleRoundTimeoutAsync(Guid roomId, int roundNumber, CancellationToken ct = default)
    {
        return _sync.ExecuteRoomActionAsync(roomId, _ =>
        {
            if (!_matches.TryGetValue(roomId, out var match))
                return ValueTask.FromResult<IReadOnlyList<Func<CancellationToken, Task>>>([]);

            RoundEndedNotification? roundEnded;
            RoundStartedNotification? nextRoundStarted = null;
            Guid nextDrawerId = Guid.Empty;
            SecretWordAssignedNotification? nextSecretWord = null;
            GameOverResult? gameOver = null;
            MatchCompletedEvent? completedEvent = null;

            lock (match.SyncRoot)
            {
                if (match.IsCompleted || match.RoundNumber != roundNumber)
                    return ValueTask.FromResult<IReadOnlyList<Func<CancellationToken, Task>>>([]);

                roundEnded = match.CreateRoundEndedNotification();
                if (match.TryAdvanceOrComplete(out gameOver, out completedEvent))
                {
                    nextRoundStarted = match.CreateRoundStartedNotification();
                    nextDrawerId = match.CurrentDrawerId;
                    nextSecretWord = match.CreateSecretWordNotification();
                    roundTimer?.StartRoundTimer(roomId, match.RoundNumber, _roundDuration, HandleRoundTimeoutAsync);
                }
                else
                {
                    roundTimer?.CancelRoomTimer(roomId);
                    _matches.TryRemove(roomId, out var removedMatch);
                    _sync.RemoveRoom(roomId);
                }
            }

            var postActions = new List<Func<CancellationToken, Task>>();
            EnqueueRoundTransitionActions(
                postActions,
                roundEnded,
                nextRoundStarted,
                nextDrawerId,
                nextSecretWord,
                gameOver,
                completedEvent);

            return ValueTask.FromResult<IReadOnlyList<Func<CancellationToken, Task>>>(postActions);
        }, ct);
    }

    private void EnqueueRoundTransitionActions(
        List<Func<CancellationToken, Task>> postActions,
        RoundEndedNotification? roundEnded,
        RoundStartedNotification? nextRoundStarted,
        Guid nextDrawerId,
        SecretWordAssignedNotification? nextSecretWord,
        GameOverResult? gameOver,
        MatchCompletedEvent? completedEvent)
    {
        if (notifier is not null)
        {
            if (roundEnded is not null)
                postActions.Add(t => notifier.NotifyRoundEndedAsync(roundEnded, t));

            if (nextRoundStarted is not null && nextSecretWord is not null)
            {
                postActions.Add(t => notifier.NotifyRoundStartedAsync(nextRoundStarted, t));
                postActions.Add(t => notifier.NotifySecretWordAssignedAsync(nextDrawerId, nextSecretWord, t));
            }

            if (gameOver is not null)
                postActions.Add(t => notifier.NotifyGameOverAsync(gameOver, t));
        }

        if (completedEvent is not null && matchEventPublisher is not null)
            postActions.Add(t => matchEventPublisher.PublishAsync(completedEvent, t).AsTask());
    }

    private static bool IsValidStroke(DrawingStroke stroke)
        => float.IsFinite(stroke.Start.X)
           && float.IsFinite(stroke.Start.Y)
           && float.IsFinite(stroke.End.X)
           && float.IsFinite(stroke.End.Y)
           && float.IsFinite(stroke.Width)
           && stroke.Width > 0f
           && stroke.Width <= 50f
           && !string.IsNullOrWhiteSpace(stroke.Color)
           && stroke.Color.Length <= 32;
}