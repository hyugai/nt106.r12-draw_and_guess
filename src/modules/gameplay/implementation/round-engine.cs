using draw_and_guess.contracts.history;
using draw_and_guess.contracts.rooms;
using drawandguess.contracts.gameplay;

namespace draw_and_guess.gameplay.implementation;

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
    public object SyncRoot { get; } = new();
    public Guid MatchId { get; } = Guid.NewGuid();
    public Guid RoomId { get; }
    public IReadOnlyList<RoomPlayer> Players { get; }
    public Dictionary<Guid, int> Scores { get; }
    public int TotalRounds => Players.Count;
    public int RoundNumber { get; private set; }
    public Guid CurrentDrawerId { get; private set; }
    public string CurrentDrawerUsername { get; private set; } = string.Empty;
    public string SecretWord { get; private set; } = string.Empty;
    public string HintMask { get; private set; } = string.Empty;
    public HashSet<Guid> GuessedPlayerIds { get; } = [];
    public bool IsCompleted { get; private set; }

    public RoomMatchState(Guid roomId, IReadOnlyList<RoomPlayer> players)
    {
        RoomId = roomId;
        Players = players;
        Scores = players.ToDictionary(p => p.UserId, _ => 0);
        AdvanceToRound(1);
    }

    public bool IsParticipant(Guid userId) => Scores.ContainsKey(userId);

    public IReadOnlyList<PlayerScore> SnapshotScores()
        => Players.Select(p => new PlayerScore(p.UserId, p.Username, Scores[p.UserId])).ToArray();

    public RoundStartedNotification CreateRoundStartedNotification()
        => new(RoomId, RoundNumber, TotalRounds, CurrentDrawerId, CurrentDrawerUsername, HintMask);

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
        var drawer = Players[(nextRoundNumber - 1) % Players.Count];
        CurrentDrawerId = drawer.UserId;
        CurrentDrawerUsername = drawer.Username;
        SecretWord = RoundEngine.PickWord(nextRoundNumber);
        HintMask = RoundEngine.BuildHintMask(SecretWord);
        GuessedPlayerIds.Clear();
    }
}
