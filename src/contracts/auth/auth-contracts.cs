namespace draw_and_guess.contracts.auth;

public sealed record LoginRequest(
    string Username,
    string Password
);

public sealed record RegisterRequest(
    string Username,
    string Password
);

public sealed record AuthResult(
    Guid UserId,
    string Username,
    string AccessToken
);

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default);

    Task<AuthResult?> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default);
}
