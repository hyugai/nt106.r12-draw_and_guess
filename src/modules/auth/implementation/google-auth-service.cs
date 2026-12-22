using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using contracts.auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace auth.implementation;

internal sealed class GoogleAuthService(
    AuthDbContext db,
    GoogleTokenClient google,
    JwtTokenService tokens,
    IOptions<GoogleOptions> options,
    TimeProvider clock
) : IGoogleAuthService
{
    private const string UniqueViolation = "23505";
    private const int MaxCreateAttempts = 10;

    public GoogleSignInConfig GetConfig() =>
        new(options.Value.IsConfigured ? options.Value.ClientId : null);

    public async Task<GoogleLoginResult> LoginAsync(
        GoogleLoginRequest request, CancellationToken ct = default)
    {
        if (!options.Value.IsConfigured)
            return GoogleLoginResult.Failure(GoogleLoginError.NotConfigured,
                "Máy chủ chưa bật đăng nhập Google.");

        if (request is null ||
            string.IsNullOrWhiteSpace(request.Code) ||
            string.IsNullOrWhiteSpace(request.CodeVerifier) ||
            string.IsNullOrWhiteSpace(request.Nonce) ||
            !IsLoopback(request.RedirectUri))
            return Rejected();

        GoogleIdentity? identity;
        try
        {
            identity = await google.ExchangeAsync(request, ct);
        }
        catch (Exception ex) when (
            ex is HttpRequestException ||
            (ex is OperationCanceledException && !ct.IsCancellationRequested))
        {
            return GoogleLoginResult.Failure(GoogleLoginError.GoogleUnavailable,
                "Máy chủ không kết nối được tới Google. Vui lòng thử lại.");
        }

        if (identity is null)
            return Rejected();

        var user = await FindOrCreateAsync(identity, ct);
        var (token, expiresAt) = tokens.CreateToken(user);
        return GoogleLoginResult.Success(
            new AuthResult(user.Id, user.Username, token, expiresAt, user.Email));
    }

    // Accounts are matched only by Google's stable subject id. They are never
    // linked by email: emails typed at registration are not verified, so that
    // would let someone pre-register another person's address.
    private async Task<User> FindOrCreateAsync(GoogleIdentity identity, CancellationToken ct)
    {
        string baseName = CreateBaseUsername(identity.Name);

        for (int attempt = 0; attempt < MaxCreateAttempts; attempt++)
        {
            var now = clock.GetUtcNow();
            var existing = await db.Users
                .SingleOrDefaultAsync(u => u.GoogleSubject == identity.Subject, ct);

            if (existing is not null)
            {
                existing.LastLoginAt = now;
                await db.SaveChangesAsync(ct);
                return existing;
            }

            string username = attempt == 0 ? baseName : WithRandomSuffix(baseName);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                NormalizedUsername = User.Normalize(username),
                GoogleSubject = identity.Subject,
                Email = identity.Email?.Length <= AuthValidator.MaxEmailLength
                    ? identity.Email : null,
                CreatedAt = now,
                LastLoginAt = now
            };
            db.Users.Add(user);

            try
            {
                await db.SaveChangesAsync(ct);
                return user;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException { SqlState: UniqueViolation })
            {
                // Username taken, or a concurrent first sign-in won: look again.
                db.Entry(user).State = EntityState.Detached;
            }
        }

        throw new InvalidOperationException("Could not allocate a username.");
    }

    // "Nguyễn Hoàng Anh" -> "Nguyen_Hoang_Anh"; always a valid username.
    internal static string CreateBaseUsername(string? name)
    {
        var result = new StringBuilder();

        foreach (char c in (name ?? "").Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            char mapped = c switch
            {
                'đ' => 'd',
                'Đ' => 'D',
                _ => char.IsAsciiLetterOrDigit(c) ? c : '_'
            };

            if (mapped != '_' || (result.Length > 0 && result[^1] != '_'))
                result.Append(mapped);
        }

        if (result.Length > AuthValidator.MaxUsernameLength)
            result.Length = AuthValidator.MaxUsernameLength;

        string username = result.ToString().Trim('_');
        return AuthValidator.ValidateUsername(username) is null
            ? username
            : WithRandomSuffix("player");
    }

    private static string WithRandomSuffix(string name)
    {
        string suffix = "_" + RandomNumberGenerator.GetInt32(100_000).ToString("D5");
        int keep = Math.Min(name.Length, AuthValidator.MaxUsernameLength - suffix.Length);
        return name[..keep].TrimEnd('_') + suffix;
    }

    private static bool IsLoopback(string? redirectUri) =>
        Uri.TryCreate(redirectUri, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttp &&
        uri.Host == "127.0.0.1";

    private static GoogleLoginResult Rejected() =>
        GoogleLoginResult.Failure(GoogleLoginError.Rejected,
            "Google không xác nhận được lần đăng nhập này. Vui lòng thử lại.");
}
