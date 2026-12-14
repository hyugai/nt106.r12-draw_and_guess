using System.Drawing;
using System.Text.Json.Serialization;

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
    public Color? AvatarBgColor { get; set; }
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

/// <summary>
/// Payload gửi riêng cho Người vẽ (Drawer) khi bắt đầu lượt vẽ.
/// </summary>
public sealed class DrawerRoundStartPayload
{
    [JsonPropertyName("role")]
    public string Role { get; init; } = "drawer";

    [JsonPropertyName("word")]
    public string Word { get; init; } = string.Empty;

    [JsonPropertyName("hintDisplay")]
    public string HintDisplay { get; init; } = string.Empty;
}

/// <summary>
/// Payload gửi cho Người đoán (Guessers) khi bắt đầu lượt vẽ.
/// Tuyệt đối không chứa chuỗi từ khóa gốc.
/// </summary>
public sealed class GuesserRoundStartPayload
{
    [JsonPropertyName("role")]
    public string Role { get; init; } = "guesser";

    [JsonPropertyName("wordLength")]
    public int[] WordLength { get; init; } = [];

    [JsonPropertyName("hintDisplay")]
    public string HintDisplay { get; init; } = string.Empty;
}
