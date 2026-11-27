using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Draw___Guess.Controls;

namespace Draw___Guess.Services;

public class MockAuthService : IAuthService
{
    private static readonly Dictionary<string, (string Password, string Email)> Accounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["player1"] = ("123456Aa", "player1@uit.edu.vn"),
        ["player2"] = ("123456Aa", "player2@uit.edu.vn"),
        ["nhom6"] = ("123456Aa", "nhom6@uit.edu.vn")
    };

    public Task<bool> LoginAsync(string user, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            return Task.FromResult(false);

        if (Accounts.TryGetValue(user.Trim(), out var acc))
            return Task.FromResult(acc.Password == pass);

        // Allow any non-empty demo login if not in dictionary, or strict?
        // For smooth UI testing, accept registered + mock accounts.
        return Task.FromResult(false);
    }

    public Task<bool> RegisterAsync(string user, string email, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(email) || pass.Length < 6)
            return Task.FromResult(false);

        if (Accounts.ContainsKey(user.Trim()))
            return Task.FromResult(false);

        Accounts[user.Trim()] = (pass, email.Trim());
        return Task.FromResult(true);
    }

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

    public event Action<IReadOnlyList<PlayerInfo>>? PlayersChanged;
    public event Action<ChatMessage>? ChatReceived;

    public IReadOnlyList<PlayerInfo> CurrentPlayers => _players;

    public void SetLocalPlayer(string username, int avatarIndex, bool isHost)
    {
        string safeName = string.IsNullOrWhiteSpace(username) ? "Người chơi" : username.Trim();
        _players.Clear();
        _players.Add(new PlayerInfo
        {
            Name = safeName,
            AvatarIndex = avatarIndex,
            IsDrawing = false,
            IsSelf = true,
            IsHost = isHost,
            Score = 0
        });
        PlayersChanged?.Invoke(_players.ToList());
    }

    public void AddPlayer(PlayerInfo player)
    {
        if (player == null || string.IsNullOrWhiteSpace(player.Name)) return;
        if (_players.Any(p => p.Name.Equals(player.Name.Trim(), StringComparison.OrdinalIgnoreCase))) return;

        _players.Add(player);
        PlayersChanged?.Invoke(_players.ToList());
    }

    public void RemovePlayer(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        int removed = _players.RemoveAll(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (removed > 0)
        {
            PlayersChanged?.Invoke(_players.ToList());
        }
    }

    public void LeaveRoom()
    {
        _players.Clear();
        PlayersChanged?.Invoke(_players.ToList());
    }

    public Task<string> CreateRoomAsync(RoomSettings s)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        string code = new string(Enumerable.Range(0, 6)
            .Select(_ => chars[Random.Shared.Next(chars.Length)])
            .ToArray());
        PlayersChanged?.Invoke(_players.ToList());
        return Task.FromResult(code);
    }

    public Task<bool> JoinRoomAsync(string code)
    {
        bool ok = !string.IsNullOrWhiteSpace(code) && code.Trim().Length == 6;
        if (ok)
        {
            PlayersChanged?.Invoke(_players.ToList());
            ChatReceived?.Invoke(new ChatMessage { Sender = "Hệ thống", Text = $"Đã tham gia phòng {code.ToLowerInvariant()}", IsSystem = true });
        }
        return Task.FromResult(ok);
    }
}

public class MockGameService : IGameService
{
    public event Action<Stroke>? StrokeReceived;
    public string CurrentWord { get; set; } = "Con mèo";

    public void SendStroke(Stroke s)
    {
        StrokeReceived?.Invoke(s);
    }

    public Task<bool> SubmitGuessAsync(string text)
    {
        bool correct = text.Trim().Equals(CurrentWord, StringComparison.OrdinalIgnoreCase);
        return Task.FromResult(correct);
    }
}
