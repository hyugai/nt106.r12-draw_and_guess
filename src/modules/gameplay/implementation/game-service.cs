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
    TimeSpan? roundDuration = null,
    TimeProvider? timeProvider = null,
    TimeSpan? hintInterval = null,
    Func<int, string>? wordPicker = null) : IGameService
{
    public static readonly TimeSpan DefaultHintInterval = TimeSpan.FromSeconds(20);
    private readonly TimeSpan _roundDuration = roundDuration ?? TimeSpan.FromSeconds(60);
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;
    private readonly TimeSpan _hintInterval = hintInterval ?? DefaultHintInterval;
    private readonly ConcurrentDictionary<Guid, RoomMatchState> _matches = new();

    public Task StartGameAsync(Guid roomId, Guid callerId, CancellationToken ct = default)
        => synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            if (_matches.ContainsKey(roomId))
                throw new InvalidOperationException("A match is already in progress in this room.");

            var room = rooms.SetPlayingState(roomId, callerId, isPlaying: true, minimumPlayers: RoomRules.MinimumRoundPlayers);
            var match = new RoomMatchState(
                roomId,
                room.Players,
                room.RoundCount,
                room.InitialHintCount,
                wordPicker,
                room.WordLanguage);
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
            EnsureDrawer(match, callerId);

            return [() => notifier.NotifyDrawingReceivedAsync(roomId, callerId, stroke)];
        }, ct);
    }

    public Task SubmitCanvasActionAsync(Guid roomId, Guid callerId, Guid matchId, int roundNumber,
        CanvasAction action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (!IsValidCanvasAction(action))
            throw new ArgumentException("Invalid canvas action.", nameof(action));

        if (action.Points is { } points)
            action = action with { Points = points.ToArray() };

        return synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            var match = GetMatch(roomId);
            EnsureRound(match, matchId, roundNumber);
            EnsureDrawer(match, callerId);
            var notification = match.ApplyCanvasAction(action);
            return notification is null ? [] : [() => notifier.NotifyCanvasActionAsync(notification)];
        }, ct);
    }

    public Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess, CancellationToken ct = default)
        => SubmitGuessAsync(roomId, callerId, guess, expectedRound: null, ct);

    public Task SubmitRoundGuessAsync(Guid roomId, Guid callerId, Guid matchId, int roundNumber,
        string guess, CancellationToken ct = default)
        => SubmitGuessAsync(roomId, callerId, guess, (matchId, roundNumber), ct);

    private Task SubmitGuessAsync(Guid roomId, Guid callerId, string guess,
        (Guid MatchId, int RoundNumber)? expectedRound, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(guess) || guess.Trim().Length > 100)
            throw new ArgumentException("Guess must be between 1 and 100 characters.", nameof(guess));

        return synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            var match = GetMatch(roomId);
            if (expectedRound is { } round)
                EnsureRound(match, round.MatchId, round.RoundNumber);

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
            if (match.AllGuessersFinished)
                FinishRound(match, actions);

            return actions;
        }, ct);
    }

    public Task LeaveRoomAsync(Guid roomId, Guid callerId, string connectionId)
        => synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            if (!rooms.TryLeaveRoom(roomId, callerId, connectionId) ||
                !_matches.TryGetValue(roomId, out var match) || !match.RemoveParticipant(callerId))
                return [];

            if (match.ActivePlayerCount < RoomRules.MinimumRoundPlayers)
            {
                CloseMatch(match);
                var cancelled = new MatchCancelledNotification(roomId, match.MatchId);
                return [() => notifier.NotifyMatchCancelledAsync(cancelled)];
            }

            var actions = new List<Func<Task>>();
            if (match.CurrentDrawerId == callerId || match.AllGuessersFinished)
                FinishRound(match, actions);
            return actions;
        });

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

    internal Task HandleHintTickAsync(Guid roomId, Guid matchId, int roundNumber, CancellationToken ct = default)
        => synchronizer.ExecuteRoomActionAsync(roomId, () =>
        {
            if (!_matches.TryGetValue(roomId, out var match) ||
                match.MatchId != matchId || match.RoundNumber != roundNumber)
            {
                return [];
            }

            if (!match.TryRevealNextHint())
                return [];

            var updated = match.CreateHintUpdatedNotification();
            return [() => notifier.NotifyHintUpdatedAsync(updated)];
        }, ct);

    private RoomMatchState GetMatch(Guid roomId)
        => _matches.TryGetValue(roomId, out var match)
            ? match
            : throw new InvalidOperationException("No active match in this room.");

    private static void EnsureRound(RoomMatchState match, Guid matchId, int roundNumber)
    {
        if (match.MatchId != matchId || match.RoundNumber != roundNumber)
            throw new InvalidOperationException("This round is no longer active.");
    }

    private static void EnsureDrawer(RoomMatchState match, Guid callerId)
    {
        if (match.CurrentDrawerId != callerId)
            throw new UnauthorizedAccessException("Only the current drawer can draw.");
    }

    private void ScheduleTimer(RoomMatchState match)
    {
        match.EndsAtUtc = _timeProvider.GetUtcNow() + _roundDuration;
        timer.StartRoundTimer(
            match.RoomId,
            match.RoundNumber,
            _roundDuration,
            (roomId, roundNumber, token) => HandleRoundTimeoutAsync(roomId, match.MatchId, roundNumber, token),
            match.HasMoreHintsToReveal ? _hintInterval : null,
            match.HasMoreHintsToReveal
                ? (roomId, roundNumber, token) => HandleHintTickAsync(roomId, match.MatchId, roundNumber, token)
                : null);
    }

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

        CloseMatch(match);

        if (completed is not null)
            actions.Insert(0, () => publisher.PublishAsync(completed).AsTask());
        if (gameOver is not null)
            actions.Add(() => notifier.NotifyGameOverAsync(gameOver));
    }

    private void CloseMatch(RoomMatchState match)
    {
        timer.CancelRoomTimer(match.RoomId);
        _matches.TryRemove(match.RoomId, out _);
        rooms.EndMatch(match.RoomId);
    }

    private static bool IsValidCanvasAction(CanvasAction action)
    {
        if (action.Kind is CanvasActionKind.Undo or CanvasActionKind.Clear)
            return action.Tool is null && action.Points is null && action.Color is null && action.Width is null;

        if (action.Kind != CanvasActionKind.Draw || action.Points is not { } points ||
            action.Color is not { Length: 7 } color || color[0] != '#' ||
            !color.Skip(1).All(Uri.IsHexDigit) ||
            action.Width is not > 0 or > 50)
            return false;

        var validCount = action.Tool switch
        {
            CanvasTool.Pen => points.Count is >= 1 and <= CanvasLimits.MaximumPoints,
            CanvasTool.Line or CanvasTool.Rectangle or CanvasTool.Ellipse => points.Count == 2,
            CanvasTool.Fill => points.Count == 1,
            _ => false
        };

        return validCount && points.All(point => point is { X: >= 0 and <= 1, Y: >= 0 and <= 1 });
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
