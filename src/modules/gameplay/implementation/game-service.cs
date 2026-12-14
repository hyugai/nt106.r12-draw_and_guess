using System.Collections.Concurrent;
using contracts.gameplay;
using contracts.history;
using contracts.rooms;

namespace gameplay.implementation;

internal sealed class GameService(
    IRoomService rooms,
    IGameNotifier notifier,
    IMatchEventPublisher publisher,
    IRoundTimer timer,
    IGameSynchronizer synchronizer,
    TimeSpan? roundDuration = null) : IGameService
{
    private const int MinPlayersToStart = 3;
    private readonly TimeSpan _roundDuration = roundDuration ?? TimeSpan.FromSeconds(60);
    private readonly ConcurrentDictionary<Guid, RoomMatchState> _matches = new();

    public Task StartGameAsync(Guid roomId, Guid callerId, CancellationToken ct = default)
        => synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            if (_matches.ContainsKey(roomId))
                throw new InvalidOperationException("A match is already in progress in this room.");

            var room = rooms.SetPlayingState(roomId, callerId, isPlaying: true, minimumPlayers: MinPlayersToStart);
            var match = new RoomMatchState(roomId, room.Players);
            _matches[roomId] = match;
            try
            {
                ScheduleTimer(match);
            }
            catch
            {
                _matches.TryRemove(roomId, out _);
                rooms.EndMatch(roomId);
                throw;
            }

            var started = new GameStartedNotification(match.MatchId, roomId, match.TotalRounds, match.SnapshotScores());
            var actions = new List<Func<Task>> { () => notifier.NotifyGameStartedAsync(started) };
            AddRoundStartedActions(match, actions);
            return actions;
        }, ct);

    public Task SubmitDrawingAsync(Guid roomId, Guid callerId, DrawingStroke stroke, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stroke);
        if (!IsValidStroke(stroke))
            throw new ArgumentException("Invalid drawing stroke.", nameof(stroke));

        return synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            var match = GetMatch(roomId);
            if (match.CurrentDrawerId != callerId)
                throw new UnauthorizedAccessException("Only the current drawer can draw.");

            return [() => notifier.NotifyDrawingReceivedAsync(roomId, callerId, stroke)];
        }, ct);
    }

    public Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(guess) || guess.Trim().Length > 100)
            throw new ArgumentException("Guess must be between 1 and 100 characters.", nameof(guess));

        return synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            var match = GetMatch(roomId);
            if (!match.IsParticipant(callerId))
                throw new UnauthorizedAccessException("Caller is not a participant in this match.");

            if (match.CurrentDrawerId == callerId)
                throw new InvalidOperationException("The current drawer cannot submit a guess.");

            if (match.GuessedPlayerIds.Contains(callerId))
                throw new InvalidOperationException("Player has already guessed the word in this round.");

            var player = match.Players.First(p => p.UserId == callerId);
            var correct = RoundEngine.NormalizeGuess(guess) == match.SecretWord;
            var guessEvent = new GuessReceivedNotification(
                roomId, callerId, player.Username, correct ? "guessed the word!" : guess.Trim(), correct);
            if (!correct)
                return [() => notifier.NotifyGuessReceivedAsync(guessEvent)];

            var guessOrder = match.GuessedPlayerIds.Count;
            match.GuessedPlayerIds.Add(callerId);
            match.Scores[callerId] += ScoreCalculator.CalculateGuesserPoints(guessOrder);
            match.Scores[match.CurrentDrawerId] += ScoreCalculator.DrawerPointsPerCorrectGuess;

            var scores = match.SnapshotScores();
            var actions = new List<Func<Task>>
            {
                () => notifier.NotifyGuessReceivedAsync(guessEvent),
                () => notifier.NotifyScoreUpdatedAsync(roomId, scores)
            };
            if (match.GuessedPlayerIds.Count == match.Players.Count - 1)
                FinishRound(match, actions);

            return actions;
        }, ct);
    }

    internal Task HandleRoundTimeoutAsync(Guid roomId, Guid matchId, int roundNumber, CancellationToken ct = default)
        => synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            if (!_matches.TryGetValue(roomId, out var match) ||
                match.MatchId != matchId || match.RoundNumber != roundNumber)
            {
                return [];
            }

            var actions = new List<Func<Task>>();
            FinishRound(match, actions);
            return actions;
        }, ct);

    private RoomMatchState GetMatch(Guid roomId)
        => _matches.TryGetValue(roomId, out var match)
            ? match
            : throw new InvalidOperationException("No active match in this room.");

    private void ScheduleTimer(RoomMatchState match)
        => timer.StartRoundTimer(match.RoomId, match.RoundNumber, _roundDuration,
            (roomId, roundNumber, token) => HandleRoundTimeoutAsync(roomId, match.MatchId, roundNumber, token));

    private void AddRoundStartedActions(RoomMatchState match, List<Func<Task>> actions)
    {
        var started = match.CreateRoundStartedNotification();
        var secret = match.CreateSecretWordNotification();
        actions.Add(() => notifier.NotifyRoundStartedAsync(started));
        actions.Add(() => notifier.NotifySecretWordAssignedAsync(started.DrawerId, secret));
    }

    private void FinishRound(RoomMatchState match, List<Func<Task>> actions)
    {
        var ended = match.CreateRoundEndedNotification();
        actions.Add(() => notifier.NotifyRoundEndedAsync(ended));

        if (match.TryAdvanceOrComplete(out var gameOver, out var completed))
        {
            ScheduleTimer(match);
            AddRoundStartedActions(match, actions);
            return;
        }

        timer.CancelRoomTimer(match.RoomId);
        _matches.TryRemove(match.RoomId, out _);
        rooms.EndMatch(match.RoomId);

        if (completed is not null)
            actions.Insert(0, () => publisher.PublishAsync(completed).AsTask());
        if (gameOver is not null)
            actions.Add(() => notifier.NotifyGameOverAsync(gameOver));
    }

    private static bool IsValidStroke(DrawingStroke stroke)
        => stroke.Start is not null
           && stroke.End is not null
           && float.IsFinite(stroke.Start.X)
           && float.IsFinite(stroke.Start.Y)
           && float.IsFinite(stroke.End.X)
           && float.IsFinite(stroke.End.Y)
           && float.IsFinite(stroke.Width)
           && stroke.Width > 0f
           && stroke.Width <= 50f
           && !string.IsNullOrWhiteSpace(stroke.Color)
           && stroke.Color.Length <= 32;
}
