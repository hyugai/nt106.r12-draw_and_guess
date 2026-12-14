using contracts.history;
using contracts.rooms;
using contracts.gameplay;

namespace gameplay.implementation;

internal sealed class RoundEngine
{
    private static readonly string[] DefaultWords =
    [
        "APPLE", "BANANA", "BICYCLE", "CASTLE", "DOLPHIN",
        "ELEPHANT", "GUITAR", "MOUNTAIN", "RAINBOW", "SUNSHINE"
    ];

    public static string PickWord(int roundNumber)
        => DefaultWords[(Math.Max(1, roundNumber) - 1 + Random.Shared.Next(DefaultWords.Length)) % DefaultWords.Length];

    public static string BuildHintMask(string secretWord)
        => string.Join(" ", secretWord.Select(c => char.IsWhiteSpace(c) ? " " : "_"));

    public static string NormalizeGuess(string guess)
        => string.Join(' ', guess.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
}

internal sealed class RoomMatchState
{
    public Guid MatchId { get; } = Guid.NewGuid();
    public Guid RoomId { get; }
    public IReadOnlyList<RoomPlayer> Players { get; }
    public Dictionary<Guid, int> Scores { get; }
    public int TotalRounds { get; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public int RoundNumber { get; private set; }
    public Guid CurrentDrawerId { get; private set; }
    public string CurrentDrawerUsername { get; private set; } = string.Empty;
    public string SecretWord { get; private set; } = string.Empty;
    public string HintMask { get; private set; } = string.Empty;
    public HashSet<Guid> GuessedPlayerIds { get; } = [];
    private readonly HashSet<Guid> _activePlayers;
    public int ActivePlayerCount => _activePlayers.Count;
    public bool AllGuessersFinished => _activePlayers.All(id => id == CurrentDrawerId || GuessedPlayerIds.Contains(id));
    public int CanvasSequence { get; private set; }
    private readonly List<CanvasAction> _canvas = [];
    private int _drawerIndex = -1;
    public bool IsCompleted { get; private set; }

    public RoomMatchState(Guid roomId, IReadOnlyList<RoomPlayer> players, int? roundCount = null)
    {
        RoomId = roomId;
        Players = players;
        TotalRounds = roundCount ?? players.Count;
        Scores = players.ToDictionary(p => p.UserId, _ => 0);
        _activePlayers = Scores.Keys.ToHashSet();
        AdvanceToRound(1);
    }

    public bool IsParticipant(Guid userId) => _activePlayers.Contains(userId);

    public bool RemoveParticipant(Guid userId) => _activePlayers.Remove(userId);

    public CanvasActionApplied? ApplyCanvasAction(CanvasAction action)
    {
        switch (action.Kind)
        {
            case CanvasActionKind.Draw when _canvas.Count >= CanvasLimits.MaximumStrokes:
                throw new InvalidOperationException("The canvas is full. Undo or clear before drawing again.");
            case CanvasActionKind.Draw:
                _canvas.Add(action);
                break;
            case CanvasActionKind.Undo when _canvas.Count > 0:
                _canvas.RemoveAt(_canvas.Count - 1);
                break;
            case CanvasActionKind.Clear when _canvas.Count > 0:
                _canvas.Clear();
                break;
            default:
                return null;
        }

        return new CanvasActionApplied(RoomId, MatchId, RoundNumber, ++CanvasSequence, action);
    }

    public IReadOnlyList<PlayerScore> SnapshotScores()
        => Players.Select(p => new PlayerScore(p.UserId, p.Username, Scores[p.UserId])).ToArray();

    public RoundStartedNotification CreateRoundStartedNotification()
        => new(RoomId, RoundNumber, TotalRounds, CurrentDrawerId, CurrentDrawerUsername, HintMask, EndsAtUtc);

    public SecretWordAssignedNotification CreateSecretWordNotification()
        => new(RoomId, RoundNumber, SecretWord);

    public RoundEndedNotification CreateRoundEndedNotification()
        => new(RoomId, RoundNumber, SecretWord, SnapshotScores());

    public bool TryAdvanceOrComplete(out GameOverResult? gameOver, out MatchCompletedEvent? completedEvent)
    {
        if (IsCompleted)
        {
            gameOver = null;
            completedEvent = null;
            return false;
        }

        if (RoundNumber < TotalRounds)
        {
            AdvanceToRound(RoundNumber + 1);
            gameOver = null;
            completedEvent = null;
            return true;
        }

        IsCompleted = true;
        var finalScores = SnapshotScores()
            .OrderByDescending(s => s.Score)
            .ThenBy(s => s.Username, StringComparer.Ordinal)
            .ToArray();

        gameOver = new GameOverResult(MatchId, RoomId, finalScores);
        completedEvent = new MatchCompletedEvent(
            MatchId,
            RoomId,
            DateTimeOffset.UtcNow,
            finalScores.Select(s => new MatchPlayerResult(s.UserId, s.Username, s.Score)).ToArray());

        return false;
    }

    private void AdvanceToRound(int nextRoundNumber)
    {
        RoundNumber = nextRoundNumber;
        do
        {
            _drawerIndex = (_drawerIndex + 1) % Players.Count;
        } while (!_activePlayers.Contains(Players[_drawerIndex].UserId));

        var drawer = Players[_drawerIndex];
        CurrentDrawerId = drawer.UserId;
        CurrentDrawerUsername = drawer.Username;
        SecretWord = RoundEngine.PickWord(nextRoundNumber);
        HintMask = RoundEngine.BuildHintMask(SecretWord);
        GuessedPlayerIds.Clear();
        CanvasSequence = 0;
        _canvas.Clear();
    }
}
