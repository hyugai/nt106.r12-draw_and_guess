namespace contracts.auth;

// ClientId is null when the server has no Google credentials configured.
public sealed record GoogleSignInConfig(string? ClientId);

// Authorization code obtained by the desktop client on its loopback
// redirect. The server exchanges it, so the client secret never ships.
public sealed record GoogleLoginRequest(
    string Code,
    string CodeVerifier,
    string RedirectUri,
    string Nonce
);

public enum GoogleLoginError
{
    None,
    NotConfigured,
    Rejected,
    GoogleUnavailable
}

public sealed record GoogleLoginResult(
    AuthResult? Auth,
    GoogleLoginError Error,
    string? Message = null
)
{
    public static GoogleLoginResult Success(AuthResult auth) =>
        new(auth, GoogleLoginError.None);

    public static GoogleLoginResult Failure(GoogleLoginError error, string message) =>
        new(null, error, message);
}

public interface IGoogleAuthService
{
    GoogleSignInConfig GetConfig();

    // Creates the account on the first sign-in.
    Task<GoogleLoginResult> LoginAsync(
        GoogleLoginRequest request,
        CancellationToken ct = default);
}
