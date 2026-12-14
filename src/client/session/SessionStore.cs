using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Draw___Guess.Session;

/// <summary>
/// Giữ phiên đăng nhập hiện tại. Nếu người dùng chọn "Ghi nhớ đăng nhập",
/// phiên được lưu xuống đĩa, mã hóa bằng DPAPI (chỉ tài khoản Windows hiện tại
/// giải mã được), để lần mở app sau không phải đăng nhập lại khi token còn hạn.
/// </summary>
public sealed class SessionStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly byte[] Entropy = "DrawGuess.Session.v1"u8.ToArray();

    private readonly string _filePath;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Phiên dùng chung cho cả ứng dụng (FormHome, SignalR, ...).</summary>
    public static SessionStore Shared { get; } = new();

    public SessionStore(string? filePath = null, Func<DateTimeOffset>? clock = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DrawGuess",
            "session.bin");
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    public AuthSession? Current { get; private set; }

    /// <summary>Token còn dùng được hay không (null nếu chưa đăng nhập hoặc đã hết hạn).</summary>
    public string? AccessToken =>
        Current is { } s && !s.IsExpired(_clock()) ? s.AccessToken : null;

    public void SignIn(AuthSession session, bool remember)
    {
        ArgumentNullException.ThrowIfNull(session);
        Current = session;

        if (remember)
            Save(session);
        else
            DeleteSavedSession();
    }

    public void SignOut()
    {
        Current = null;
        DeleteSavedSession();
    }

    /// <summary>
    /// Đọc phiên đã ghi nhớ. Trả về null (và xóa file) nếu không có,
    /// hỏng hoặc token đã hết hạn.
    /// </summary>
    public AuthSession? TryRestore()
    {
        if (!File.Exists(_filePath))
            return null;

        try
        {
            byte[] json = ProtectedData.Unprotect(
                File.ReadAllBytes(_filePath), Entropy, DataProtectionScope.CurrentUser);
            var session = JsonSerializer.Deserialize<AuthSession>(json, JsonOptions);

            if (session is null ||
                string.IsNullOrWhiteSpace(session.AccessToken) ||
                session.IsExpired(_clock()))
            {
                DeleteSavedSession();
                return null;
            }

            Current = session;
            return session;
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException or IOException)
        {
            DeleteSavedSession();
            return null;
        }
    }

    private void Save(AuthSession session)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(session, JsonOptions);
            File.WriteAllBytes(_filePath,
                ProtectedData.Protect(json, Entropy, DataProtectionScope.CurrentUser));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            // Không lưu được thì vẫn đăng nhập bình thường, chỉ là lần sau phải đăng nhập lại.
        }
    }

    private void DeleteSavedSession()
    {
        try
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
