using System.Text;
using contracts.history;
using contracts.rooms;
using contracts.gameplay;

namespace gameplay.implementation;

internal sealed class RoundEngine
{
    public static string PickWord(int roundNumber) => PickWord(roundNumber, WordLanguage.English);

    public static string PickWord(int roundNumber, WordLanguage language)
        => WordBank.PickWord(language);

    public static int CalculateMaxRevealedHints(string secretWord)
    {
        if (string.IsNullOrWhiteSpace(secretWord))
            return 0;

        var letterCount = secretWord.Count(c => !char.IsWhiteSpace(c));
        return letterCount <= 1 ? 0 : Math.Min(RoomRules.MaximumHints, letterCount - 1);
    }

    public static string BuildHintMask(string secretWord, IReadOnlySet<int>? revealedIndices = null)
        => string.Join(" ", secretWord.Select((c, index) =>
            char.IsWhiteSpace(c)
                ? " "
                : revealedIndices is not null && revealedIndices.Contains(index)
                    ? c.ToString()
                    : "_"));

    public static int RevealRandomHints(
        string secretWord,
        HashSet<int> revealedIndices,
        int countToReveal,
        Random? random = null)
    {
        if (countToReveal <= 0)
            return 0;

        var candidates = new List<int>();
        for (var i = 0; i < secretWord.Length; i++)
        {
            if (!char.IsWhiteSpace(secretWord[i]) && !revealedIndices.Contains(i))
                candidates.Add(i);
        }

        var toReveal = Math.Min(countToReveal, candidates.Count);
        if (toReveal == 0)
            return 0;

        var rng = random ?? Random.Shared;
        for (var i = 0; i < toReveal; i++)
        {
            var j = rng.Next(i, candidates.Count);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            revealedIndices.Add(candidates[i]);
        }

        return toReveal;
    }

    public static string NormalizeGuess(string guess)
        => string.Join(' ', guess.Normalize(NormalizationForm.FormC).Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
}

internal sealed class RoomMatchState
{
    public Guid MatchId { get; } = Guid.NewGuid();
    public Guid RoomId { get; }
    public IReadOnlyList<RoomPlayer> Players { get; }
    public Dictionary<Guid, int> Scores { get; }
    public int TotalRounds { get; }
    public int InitialHintCount { get; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public int RoundNumber { get; private set; }
    public Guid CurrentDrawerId { get; private set; }
    public string CurrentDrawerUsername { get; private set; } = string.Empty;
    public string SecretWord { get; private set; } = string.Empty;
    public string HintMask { get; private set; } = string.Empty;
    public HashSet<Guid> GuessedPlayerIds { get; } = [];
    private readonly HashSet<Guid> _activePlayers;
    private readonly HashSet<string> _usedWords = new(StringComparer.Ordinal);
    private readonly Func<int, string> _wordPicker;
    private readonly HashSet<int> _revealedHintIndices = [];
    private int _maxRevealedHints;
    public bool HasMoreHintsToReveal => _revealedHintIndices.Count < _maxRevealedHints;
    public int ActivePlayerCount => _activePlayers.Count;
    public bool AllGuessersFinished => _activePlayers.All(id => id == CurrentDrawerId || GuessedPlayerIds.Contains(id));
    public int CanvasSequence { get; private set; }
    private readonly List<CanvasAction> _canvas = [];
    private int _drawerIndex = -1;
    public bool IsCompleted { get; private set; }

    public RoomMatchState(
        Guid roomId,
        IReadOnlyList<RoomPlayer> players,
        int? roundCount = null,
        int initialHintCount = 0,
        Func<int, string>? wordPicker = null,
        WordLanguage wordLanguage = WordLanguage.English)
    {
        RoomId = roomId;
        Players = players;
        TotalRounds = roundCount ?? players.Count;
        InitialHintCount = Math.Clamp(initialHintCount, RoomRules.MinimumInitialHints, RoomRules.MaximumHints);
        _wordPicker = wordPicker ?? (_ => WordBank.PickWord(wordLanguage, _usedWords));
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

    public HintUpdatedNotification CreateHintUpdatedNotification()
        => new(RoomId, RoundNumber, HintMask);

    public bool TryRevealNextHint()
    {
        if (_revealedHintIndices.Count >= _maxRevealedHints)
            return false;

        if (RoundEngine.RevealRandomHints(SecretWord, _revealedHintIndices, 1) == 0)
            return false;

        HintMask = RoundEngine.BuildHintMask(SecretWord, _revealedHintIndices);
        return true;
    }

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
        SecretWord = _wordPicker(nextRoundNumber);
        _usedWords.Add(SecretWord);
        _revealedHintIndices.Clear();
        _maxRevealedHints = RoundEngine.CalculateMaxRevealedHints(SecretWord);
        var initialRevealCount = Math.Min(InitialHintCount, _maxRevealedHints);
        RoundEngine.RevealRandomHints(SecretWord, _revealedHintIndices, initialRevealCount);
        HintMask = RoundEngine.BuildHintMask(SecretWord, _revealedHintIndices);
        GuessedPlayerIds.Clear();
        CanvasSequence = 0;
        _canvas.Clear();
    }
}
