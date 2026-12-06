using System;

namespace Draw___Guess.Session;

/// <summary>
/// Phiên đăng nhập do server cấp (khớp với AuthResult của /api/auth/*).
/// AccessToken là JWT, gửi kèm header "Authorization: Bearer ..." hoặc
/// AccessTokenProvider của SignalR.
/// </summary>
public sealed record AuthSession(
    Guid UserId,
    string Username,
    string AccessToken,
    DateTimeOffset ExpiresAt)
{
    // Coi token là hết hạn sớm hơn một chút để tránh gửi token sắp hết hạn.
    public static readonly TimeSpan ExpirySkew = TimeSpan.FromSeconds(30);

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt - ExpirySkew;
}
