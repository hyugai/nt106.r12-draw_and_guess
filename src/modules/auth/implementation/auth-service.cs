using contracts.auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace auth.implementation;

internal sealed class AuthService(
    AuthDbContext db,
    IPasswordHasher<User> hasher,
    JwtTokenService tokens,
    TimeProvider clock
) : IAuthService
{
    private const string UniqueViolation = "23505";

    // Verified against when the user does not exist, so a missing user and a
    // wrong password take about the same time (no username enumeration).
    private static readonly Lazy<string> DummyHash = new(() =>
        new PasswordHasher<User>().HashPassword(new User(), "Dummy-Password-1"));

    public async Task<RegisterResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default)
    {
        if (request is null)
            return RegisterResult.Failure(
                RegisterError.InvalidInput, "Thiếu dữ liệu đăng ký.");

        string? error = AuthValidator.ValidateRegistration(
            request.Username, request.Password, request.Email);

        if (error is not null)
            return RegisterResult.Failure(RegisterError.InvalidInput, error);

        string username = request.Username.Trim();
        string? email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : request.Email.Trim();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            NormalizedUsername = User.Normalize(username),
            Email = email,
            CreatedAt = clock.GetUtcNow()
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);

        try
        {
            // The unique index decides the winner of concurrent registrations.
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: UniqueViolation })
        {
            db.Entry(user).State = EntityState.Detached;
            return RegisterResult.Failure(
                RegisterError.UsernameTaken, "Tài khoản đã tồn tại.");
        }

        return RegisterResult.Success(Issue(user));
    }

    public async Task<AuthResult?> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrEmpty(request.Password) ||
            request.Password.Length > AuthValidator.MaxPasswordLength ||
            request.Username.Trim().Length > AuthValidator.MaxUsernameLength)
        {
            return null;
        }

        string normalized = User.Normalize(request.Username);

        var user = await db.Users
            .SingleOrDefaultAsync(u => u.NormalizedUsername == normalized, ct);

        // Google-only accounts have no password and must look like unknown users.
        if (user is null || user.PasswordHash.Length == 0)
        {
            hasher.VerifyHashedPassword(new User(), DummyHash.Value, request.Password);
            return null;
        }

        var verification = hasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, request.Password);

        user.LastLoginAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);

        return Issue(user);
    }

    private AuthResult Issue(User user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResult(user.Id, user.Username, token, expiresAt, user.Email);
    }
}
