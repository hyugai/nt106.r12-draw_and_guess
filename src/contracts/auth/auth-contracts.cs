namespace contracts.auth;

public sealed record LoginRequest(
    string Username,
    string Password
);

public sealed record RegisterRequest(
    string Username,
    string Password,
    string? Email = null
);

// Email is only ever sent to the account's own user.
public sealed record AuthResult(
    Guid UserId,
    string Username,
    string AccessToken,
    DateTimeOffset ExpiresAt,
    string? Email = null
);

public enum RegisterError
{
    None,
    InvalidInput,
    UsernameTaken
}

public sealed record RegisterResult(
    AuthResult? Auth,
    RegisterError Error,
    string? Message = null
)
{
    public bool Succeeded => Error == RegisterError.None && Auth is not null;

    public static RegisterResult Success(AuthResult auth) =>
        new(auth, RegisterError.None);

    public static RegisterResult Failure(RegisterError error, string message) =>
        new(null, error, message);
}

public interface IAuthService
{
    // Returns null when the credentials are invalid.
    Task<AuthResult?> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default);

    Task<RegisterResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default);
}
