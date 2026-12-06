using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Draw___Guess.Controls;
using Draw___Guess.Session;

namespace Draw___Guess.Services;

public class MockAuthService : IAuthService
{
    private static readonly Dictionary<string, (string Password, string Email)> Accounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["admin"] = ("Demo@123", "admin@uit.edu.vn"),
        ["client"] = ("Demo@123", "client@uit.edu.vn"),
    };

    public Task<AuthOutcome> LoginAsync(string user, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            return Task.FromResult(AuthOutcome.Fail("Vui lòng nhập đầy đủ tài khoản và mật khẩu."));

        if (Accounts.TryGetValue(user.Trim(), out var acc) && acc.Password == pass)
            return Task.FromResult(AuthOutcome.Success(CreateSession(user.Trim())));

        return Task.FromResult(AuthOutcome.Fail("Tài khoản hoặc mật khẩu không đúng!"));
    }

    public Task<AuthOutcome> RegisterAsync(string user, string email, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(email) || pass.Length < 6)
            return Task.FromResult(AuthOutcome.Fail("Thông tin không hợp lệ."));

        if (Accounts.ContainsKey(user.Trim()))
            return Task.FromResult(AuthOutcome.Fail("Tài khoản đã tồn tại."));

        Accounts[user.Trim()] = (pass, email.Trim());
        return Task.FromResult(AuthOutcome.Success(CreateSession(user.Trim())));
    }

    private static AuthSession CreateSession(string user) =>
        new(Guid.NewGuid(), user, "mock-token", DateTimeOffset.UtcNow.AddHours(1));

    public Task SendOtpAsync(string email) => Task.CompletedTask;

    public Task<bool> ResetPasswordAsync(string email, string otp, string newPass)
    {
        if (string.IsNullOrWhiteSpace(otp) || newPass.Length < 6)
            return Task.FromResult(false);

        foreach (var kv in Accounts)
        {
            if (kv.Value.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                Accounts[kv.Key] = (newPass, kv.Value.Email);
                return Task.FromResult(true);
            }
        }
        return Task.FromResult(true);
    }
}

public class MockRoomService : IRoomService
{
    private readonly List<PlayerInfo> _players = [];
    private readonly IconPoolManager _iconPool = new();
    private readonly object _sync = new();

    public event Action<IReadOnlyList<PlayerInfo>>? PlayersChanged;
    public event Action<ChatMessage>? ChatReceived;

    public IReadOnlyList<PlayerInfo> CurrentPlayers
    {
        get
        {
            lock (_sync)
            {
                return _players.ToList();
            }
        }
    }

    public IReadOnlyList<int> GetAvailableIcons()
    {
        lock (_sync)
        {
            return _iconPool.GetAvailableIcons(_players.Select(p => p.AvatarIndex));
        }
    }

    public void SetLocalPlayer(string username, int avatarIndex, bool isHost)
    {
        string safeName = string.IsNullOrWhiteSpace(username) ? "Người chơi" : username.Trim();
        List<PlayerInfo> snapshot;
        lock (_sync)
        {
            _players.Clear();
            var assigned = _iconPool.AllocateIcon([]);
            _players.Add(new PlayerInfo
            {
                Name = safeName,
                AvatarIndex = assigned.IconIndex,
                AvatarBgColor = assigned.FallbackBackgroundColor,
                IsDrawing = false,
                IsSelf = true,
                IsHost = isHost,
                Score = 0
            });
            snapshot = _players.ToList();
        }
        PlayersChanged?.Invoke(snapshot);
    }

    public PlayerInfo? JoinPlayer(string username, bool isHost = false, bool isSelf = false)
    {
        if (string.IsNullOrWhiteSpace(username)) return null;
        var player = new PlayerInfo
        {
            Name = username,
            IsDrawing = false,
            IsSelf = isSelf,
            IsHost = isHost,
            Score = 0
        };
        return TryAddPlayer(player) ? player : null;
    }

    public void AddPlayer(PlayerInfo player)
    {
        if (player == null) return;
        TryAddPlayer(player);
    }

    private bool TryAddPlayer(PlayerInfo player)
    {
        if (string.IsNullOrWhiteSpace(player.Name)) return false;
        string trimmed = player.Name.Trim();
        List<PlayerInfo> snapshot;
        lock (_sync)
        {
            if (_players.Any(p => p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
                return false;

            var assigned = _iconPool.AllocateIcon(_players.Select(p => p.AvatarIndex));
            player.Name = trimmed;
            player.AvatarIndex = assigned.IconIndex;
            player.AvatarBgColor = assigned.FallbackBackgroundColor;

            _players.Add(player);
            snapshot = _players.ToList();
        }
        PlayersChanged?.Invoke(snapshot);
        return true;
    }

    public void RemovePlayer(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        List<PlayerInfo>? snapshot = null;
        lock (_sync)
        {
            int removed = _players.RemoveAll(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                snapshot = _players.ToList();
            }
        }
        if (snapshot != null)
        {
            PlayersChanged?.Invoke(snapshot);
        }
    }

    public void LeaveRoom()
    {
        List<PlayerInfo> snapshot;
        lock (_sync)
        {
            _players.Clear();
            snapshot = _players.ToList();
        }
        PlayersChanged?.Invoke(snapshot);
    }

    public Task<string> CreateRoomAsync(RoomSettings s)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        string code = new string(Enumerable.Range(0, 6)
            .Select(_ => chars[Random.Shared.Next(chars.Length)])
            .ToArray());
        PlayersChanged?.Invoke(CurrentPlayers);
        return Task.FromResult(code);
    }

    public Task<bool> JoinRoomAsync(string code)
    {
        bool ok = !string.IsNullOrWhiteSpace(code) && code.Trim().Length == 6;
        if (ok)
        {
            PlayersChanged?.Invoke(CurrentPlayers);
            ChatReceived?.Invoke(new ChatMessage { Sender = "Hệ thống", Text = $"Đã tham gia phòng {code.Trim().ToLowerInvariant()}", IsSystem = true });
        }
        return Task.FromResult(ok);
    }
}

public class MockGameService : IGameService
{
    private static readonly string[] VietnameseWords =
    [
        "CON MÈO",
        "CON MÈO ĐEN",
        "QUẢ TÁO",
        "NGÔI NHÀ",
        "XE ĐẠP",
        "MẶT TRỜI",
        "CÁI BÀN",
        "ĐỒNG HỒ",
        "CÂY CẦU",
        "CON CÁ"
    ];

    private static readonly string[] EnglishWords =
    [
        "BLACK CAT",
        "APPLE TREE",
        "BICYCLE",
        "SUNSHINE",
        "COFFEE CUP",
        "RAINBOW",
        "MOUNTAIN",
        "GUITAR"
    ];

    private readonly object _sync = new();
    private string _secretWord = "CON MÈO";
    private string _currentHintDisplay = "_ _ _   _ _ _";
    private int[] _currentWordLength = [3, 3];

    public event Action<Stroke>? StrokeReceived;
    public event Action<DrawerRoundStartPayload>? DrawerRoundStarted;
    public event Action<GuesserRoundStartPayload>? GuesserRoundStarted;

    public void SendStroke(Stroke s)
    {
        StrokeReceived?.Invoke(s);
    }

    public Task StartRoundAsync(RoomSettings settings, string drawerName, bool isLocalPlayerDrawer, string? selectedWord = null)
    {
        settings ??= new RoomSettings();
        string word;
        int[] wordLength;
        string hintDisplay;

        lock (_sync)
        {
            _secretWord = PickWord(settings, selectedWord);
            _currentWordLength = WordHintGenerator.GetWordLengths(_secretWord);
            _currentHintDisplay = WordHintGenerator.GenerateHintDisplay(_secretWord, settings.HintsCount);
            word = _secretWord;
            wordLength = _currentWordLength;
            hintDisplay = _currentHintDisplay;
        }

        if (isLocalPlayerDrawer)
        {
            DrawerRoundStarted?.Invoke(CreateDrawerPayload(word));
        }
        else
        {
            GuesserRoundStarted?.Invoke(CreateGuesserPayload(wordLength, hintDisplay));
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Tạo payload riêng cho từng vai trò (Server -> Client) để đảm bảo người đoán
    /// tuyệt đối không nhận được từ khóa gốc trong dữ liệu truyền đi.
    /// </summary>
    public object CreateRoundStartPayloadForRole(bool isDrawer)
    {
        lock (_sync)
        {
            return isDrawer
                ? CreateDrawerPayload(_secretWord)
                : CreateGuesserPayload(_currentWordLength, _currentHintDisplay);
        }
    }

    public Task<bool> SubmitGuessAsync(string text)
    {
        string normalizedGuess = NormalizePhrase(text);
        if (normalizedGuess.Length == 0)
            return Task.FromResult(false);

        string secret;
        lock (_sync)
        {
            secret = _secretWord;
        }

        bool correct = normalizedGuess.Equals(secret, StringComparison.OrdinalIgnoreCase);
        return Task.FromResult(correct);
    }

    private static DrawerRoundStartPayload CreateDrawerPayload(string word) => new()
    {
        Role = "drawer",
        Word = word,
        HintDisplay = word
    };

    private static GuesserRoundStartPayload CreateGuesserPayload(int[] wordLength, string hintDisplay) => new()
    {
        Role = "guesser",
        WordLength = [.. wordLength],
        HintDisplay = hintDisplay
    };

    private static string PickWord(RoomSettings settings, string? selectedWord)
    {
        string normalizedSelected = NormalizePhrase(selectedWord);
        if (normalizedSelected.Length > 0)
            return normalizedSelected;

        var custom = (settings.CustomWords ?? string.Empty)
            .Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizePhrase)
            .Where(w => w.Length > 0)
            .ToArray();

        if (settings.OnlyCustomWords && custom.Length > 0)
            return custom[Random.Shared.Next(custom.Length)];

        string[] basePool = settings.Language.Equals("English", StringComparison.OrdinalIgnoreCase)
            ? EnglishWords
            : VietnameseWords;

        if (custom.Length > 0)
        {
            var combined = basePool.Concat(custom).ToArray();
            return combined[Random.Shared.Next(combined.Length)];
        }

        return basePool[Random.Shared.Next(basePool.Length)];
    }

    private static string NormalizePhrase(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        string[] parts = raw.Normalize(NormalizationForm.FormC)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts).ToUpperInvariant();
    }
}
