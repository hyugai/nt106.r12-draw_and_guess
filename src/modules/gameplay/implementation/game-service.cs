using System.Collections.Concurrent;
using draw_and_guess.contracts.history;
using draw_and_guess.contracts.rooms;
using drawandguess.contracts.gameplay;

namespace draw_and_guess.gameplay.implementation;

internal sealed class GameService(
    IRoomService? roomService = null,
    IGameNotifier? notifier = null,
    IMatchEventPublisher? matchEventPublisher = null) : IGameService
{
    private const int MinPlayersToStart = 3;
    private readonly ConcurrentDictionary<Guid, RoomMatchState> _matches = new();

    public async Task StartGameAsync(Guid roomId, Guid callerId, CancellationToken ct = default)
    {
        if (roomService is null)
            throw new InvalidOperationException("IRoomService is not registered.");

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

        lock (match.SyncRoot)
        {
            gameStarted = new GameStartedNotification(match.MatchId, roomId, match.TotalRounds, match.SnapshotScores());
            roundStarted = match.CreateRoundStartedNotification();
            drawerId = match.CurrentDrawerId;
            secretWord = match.CreateSecretWordNotification();
        }

        if (notifier is not null)
        {
            await notifier.NotifyGameStartedAsync(gameStarted, ct);
            await notifier.NotifyRoundStartedAsync(roundStarted, ct);
            await notifier.NotifySecretWordAssignedAsync(drawerId, secretWord, ct);
        }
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

    public async Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(guess) || guess.Trim().Length > 100)
            throw new ArgumentException("Guess must be between 1 and 100 characters.", nameof(guess));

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
                    }
                    else
                    {
                        _matches.TryRemove(roomId, out _);
                    }
                }
            }
        }

        if (notifier is not null)
        {
            await notifier.NotifyGuessReceivedAsync(guessNotification, ct);
            if (updatedScores is not null)
                await notifier.NotifyScoreUpdatedAsync(roomId, updatedScores, ct);
        }

        await PublishRoundTransitionAsync(roomId, roundEnded, nextRoundStarted, nextDrawerId, nextSecretWord, gameOver, completedEvent, ct);
    }

    internal async Task HandleRoundTimeoutAsync(Guid roomId, int roundNumber, CancellationToken ct = default)
    {
        if (!_matches.TryGetValue(roomId, out var match))
            return;

        RoundEndedNotification? roundEnded;
        RoundStartedNotification? nextRoundStarted = null;
        Guid nextDrawerId = Guid.Empty;
        SecretWordAssignedNotification? nextSecretWord = null;
        GameOverResult? gameOver = null;
        MatchCompletedEvent? completedEvent = null;

        lock (match.SyncRoot)
        {
            if (match.IsCompleted || match.RoundNumber != roundNumber)
                return;

            roundEnded = match.CreateRoundEndedNotification();
            if (match.TryAdvanceOrComplete(out gameOver, out completedEvent))
            {
                nextRoundStarted = match.CreateRoundStartedNotification();
                nextDrawerId = match.CurrentDrawerId;
                nextSecretWord = match.CreateSecretWordNotification();
            }
            else
            {
                _matches.TryRemove(roomId, out _);
            }
        }

        await PublishRoundTransitionAsync(roomId, roundEnded, nextRoundStarted, nextDrawerId, nextSecretWord, gameOver, completedEvent, ct);
    }

    private async Task PublishRoundTransitionAsync(
        Guid roomId,
        RoundEndedNotification? roundEnded,
        RoundStartedNotification? nextRoundStarted,
        Guid nextDrawerId,
        SecretWordAssignedNotification? nextSecretWord,
        GameOverResult? gameOver,
        MatchCompletedEvent? completedEvent,
        CancellationToken ct)
    {
        if (notifier is not null)
        {
            if (roundEnded is not null)
                await notifier.NotifyRoundEndedAsync(roundEnded, ct);

            if (nextRoundStarted is not null && nextSecretWord is not null)
            {
                await notifier.NotifyRoundStartedAsync(nextRoundStarted, ct);
                await notifier.NotifySecretWordAssignedAsync(nextDrawerId, nextSecretWord, ct);
            }

            if (gameOver is not null)
                await notifier.NotifyGameOverAsync(gameOver, ct);
        }

        if (completedEvent is not null && matchEventPublisher is not null)
            await matchEventPublisher.PublishAsync(completedEvent, ct);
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
