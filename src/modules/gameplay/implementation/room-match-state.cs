using contracts;
using contracts.gameplay;
using contracts.history;
using contracts.rooms;

namespace draw_and_guess.gameplay.implementation;

internal sealed class RoomMatchState
{
    private static readonly string[] SecretWords = ["apple", "bridge", "castle", "dragon", "planet"];

    public RoomMatchState(Guid roomId, IReadOnlyList<RoomPlayer> players)
    {
        RoomId = roomId;
        MatchId = Guid.NewGuid();
        Players = players;
        TotalRounds = Math.Max(1, players.Count);
        Scores = players.ToDictionary(p => p.UserId, _ => 0);
        CurrentDrawerId = players[0].UserId;
        SecretWord = SecretWords[0];
    }

    public Guid RoomId { get; }
    public Guid MatchId { get; }
    public IReadOnlyList<RoomPlayer> Players { get; }
    public int TotalRounds { get; }
    public int RoundNumber { get; private set; } = 1;
    public Guid CurrentDrawerId { get; private set; }
    public string SecretWord { get; private set; }
    public Dictionary<Guid, int> Scores { get; }
    public HashSet<Guid> GuessedPlayerIds { get; } = [];
    public bool IsCompleted { get; private set; }
    public object SyncRoot { get; } = new();

    public bool IsParticipant(Guid playerId) => Scores.ContainsKey(playerId);

    public IReadOnlyList<PlayerScore> SnapshotScores()
        => Players.Select(p => new PlayerScore(p.UserId, p.Username, Scores[p.UserId])).ToArray();

    public RoundStartedNotification CreateRoundStartedNotification()
        => new(RoomId, RoundNumber);

    public SecretWordAssignedNotification CreateSecretWordNotification()
        => new(RoomId, RoundNumber, SecretWord);

    public RoundEndedNotification CreateRoundEndedNotification()
        => new(RoomId, RoundNumber);

    public bool TryAdvanceOrComplete(out GameOverResult? gameOver, out MatchCompletedEvent? completedEvent)
    {
        if (RoundNumber >= TotalRounds)
        {
            IsCompleted = true;
            var scores = SnapshotScores();
            gameOver = new GameOverResult(MatchId, RoomId, scores);
            completedEvent = new MatchCompletedEvent(
                MatchId,
                RoomId,
                DateTimeOffset.UtcNow,
                scores.Select(s => new MatchPlayerResult(s.UserId, s.Username, s.Score)).ToArray());
            return false;
        }

        RoundNumber++;
        CurrentDrawerId = Players[(RoundNumber - 1) % Players.Count].UserId;
        SecretWord = SecretWords[(RoundNumber - 1) % SecretWords.Length];
        GuessedPlayerIds.Clear();
        gameOver = null;
        completedEvent = null;
        return true;
    }
}

internal static class RoundEngine
{
    public static string NormalizeGuess(string guess) => guess.Trim().ToLowerInvariant();
}

internal static class ScoreCalculator
{
    public const int DrawerPointsPerCorrectGuess = 5;

    public static int CalculateGuesserPoints(int guessOrder) => Math.Max(1, 10 - guessOrder);
}
