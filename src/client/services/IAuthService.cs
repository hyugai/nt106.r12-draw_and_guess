using System.Threading.Tasks;
using Draw___Guess.Session;

namespace Draw___Guess.Services;

public interface IAuthService
{
    Task<AuthOutcome> LoginAsync(string user, string pass);
    Task<AuthOutcome> RegisterAsync(string user, string email, string pass);
    Task SendOtpAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string otp, string newPass);
}

/// <summary>
/// Kết quả đăng nhập / đăng ký. Thành công thì có Session (token);
/// thất bại thì có ErrorMessage để hiển thị cho người dùng.
/// </summary>
public sealed record AuthOutcome(bool Succeeded, AuthSession? Session, string? ErrorMessage)
{
    public static AuthOutcome Success(AuthSession session) => new(true, session, null);
    public static AuthOutcome Fail(string message) => new(false, null, message);
}
