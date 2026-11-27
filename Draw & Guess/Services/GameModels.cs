namespace Draw___Guess.Services;

public class RoomSettings
{
    public int MaxPlayers { get; set; } = 8;
    public string Language { get; set; } = "Tiếng Việt";
    public int DrawTimeSeconds { get; set; } = 80;
    public int Rounds { get; set; } = 3;
    public string GameMode { get; set; } = "Bình thường";
    public int WordCount { get; set; } = 3;
    public int HintsCount { get; set; } = 2;
    public string CustomWords { get; set; } = string.Empty;
    public bool OnlyCustomWords { get; set; }
}

public class PlayerInfo
{
    public string Name { get; set; } = string.Empty;
    public int AvatarIndex { get; set; }
    public bool IsDrawing { get; set; }
    public bool IsSelf { get; set; }
    public bool IsHost { get; set; }
    public int Score { get; set; }
    public bool HasGuessed { get; set; }
}

public class ChatMessage
{
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public bool IsCorrectGuess { get; set; }
}
