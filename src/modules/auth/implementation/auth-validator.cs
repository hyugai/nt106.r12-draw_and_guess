using System.Text.RegularExpressions;

namespace auth.implementation;

// Same rules as the WinForms client (KiemTraDuLieu) so both sides agree.
internal static partial class AuthValidator
{
    public const int MinUsernameLength = 4;
    public const int MaxUsernameLength = 20;
    public const int MinPasswordLength = 6;
    public const int MaxPasswordLength = 128;
    public const int MaxEmailLength = 100;

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*\z")]
    private static partial Regex UsernamePattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+\z")]
    private static partial Regex EmailPattern();

    public static string? ValidateUsername(string? username)
    {
        username = username?.Trim() ?? "";

        if (username.Length == 0)
            return "Vui lòng nhập tài khoản.";

        if (username.Length < MinUsernameLength ||
            username.Length > MaxUsernameLength)
            return "Tài khoản phải có từ 4 đến 20 ký tự.";

        if (!UsernamePattern().IsMatch(username))
            return "Tài khoản chỉ gồm chữ, số, dấu gạch dưới và không bắt đầu bằng số.";

        return null;
    }

    public static string? ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return "Vui lòng nhập mật khẩu.";

        if (password.Length < MinPasswordLength)
            return "Mật khẩu phải có ít nhất 6 ký tự.";

        if (password.Length > MaxPasswordLength)
            return "Mật khẩu quá dài.";

        if (!password.Any(char.IsUpper) || !password.Any(char.IsDigit))
            return "Mật khẩu cần ít nhất 1 chữ in hoa và 1 chữ số.";

        if (password.Any(char.IsWhiteSpace))
            return "Mật khẩu không được chứa khoảng trắng.";

        return null;
    }

    public static string? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null; // optional

        email = email.Trim();

        if (email.Length > MaxEmailLength || !EmailPattern().IsMatch(email))
            return "Email không hợp lệ.";

        return null;
    }

    public static string? ValidateRegistration(
        string? username, string? password, string? email) =>
        ValidateUsername(username)
        ?? ValidatePassword(password)
        ?? ValidateEmail(email);
}
