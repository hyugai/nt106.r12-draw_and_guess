using System.Net;

namespace contracts.auth;

public static class GoogleSignInTransport
{
    // The desktop app can also talk to a server running on the same machine.
    public static bool IsAllowed(string scheme, string host) =>
        scheme == Uri.UriSchemeHttps ||
        (scheme == Uri.UriSchemeHttp &&
         (host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
          (IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address))));
}

// ClientId is null when Google sign-in is unavailable for this connection.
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
