using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using contracts.auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace auth.implementation;

internal sealed record GoogleIdentity(string Subject, string? Email, string? Name);

// Talks to Google: exchanges the authorization code and validates the ID token.
internal sealed class GoogleTokenClient(
    IHttpClientFactory httpClients,
    IOptions<GoogleOptions> options,
    ILogger<GoogleTokenClient> logger)
{
    public const string HttpClientName = "google";

    private const string MetadataUrl =
        "https://accounts.google.com/.well-known/openid-configuration";
    private const string TokenUrl = "https://oauth2.googleapis.com/token";

    private readonly GoogleOptions _options = options.Value;
    private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false };

    // Caches Google's signing keys and refreshes them when they rotate.
    private readonly ConfigurationManager<OpenIdConnectConfiguration> _metadata = new(
        MetadataUrl,
        new OpenIdConnectConfigurationRetriever(),
        new HttpDocumentRetriever(httpClients.CreateClient(HttpClientName)));

    // Returns null when Google rejects the code or the ID token is invalid.
    // Throws HttpRequestException when Google cannot be reached.
    public async Task<GoogleIdentity?> ExchangeAsync(
        GoogleLoginRequest request, CancellationToken ct)
    {
        using var http = httpClients.CreateClient(HttpClientName);
        using var response = await http.PostAsync(TokenUrl, new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = request.Code,
                ["code_verifier"] = request.CodeVerifier,
                ["redirect_uri"] = request.RedirectUri,
                ["client_id"] = _options.ClientId,
                ["client_secret"] = _options.ClientSecret
            }), ct);

        if ((int)response.StatusCode is >= 400 and < 500)
        {
            var error = GetErrorCode(await response.Content.ReadAsByteArrayAsync(ct));
            logger.LogWarning("Google rejected the authorization code: {Status} {ErrorCode}",
                (int)response.StatusCode, error);
            return null;
        }

        response.EnsureSuccessStatusCode();

        TokenResponse? body;
        try
        {
            body = await response.Content.ReadFromJsonAsync<TokenResponse>(ct);
        }
        catch (JsonException)
        {
            throw new HttpRequestException("Google returned an unreadable token response.");
        }
        return string.IsNullOrEmpty(body?.IdToken)
            ? null
            : await ValidateAsync(body.IdToken, request.Nonce, ct);
    }

    // Only known protocol codes may reach the logs. Descriptions can echo request data.
    internal static string GetErrorCode(byte[] json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("error", out var error) &&
                error.ValueKind == JsonValueKind.String &&
                error.GetString() is "invalid_client" or "invalid_grant" or "invalid_request" or
                    "unauthorized_client" or "unsupported_grant_type" or "invalid_scope" or
                    "redirect_uri_mismatch" or "access_denied")
                return error.GetString()!;
        }
        catch (JsonException)
        {
            // An intermediary can return HTML or an empty response.
        }
        return "unknown";
    }

    private async Task<GoogleIdentity?> ValidateAsync(
        string idToken, string nonce, CancellationToken ct)
    {
        OpenIdConnectConfiguration metadata;
        try
        {
            metadata = await _metadata.GetConfigurationAsync(ct);
        }
        catch (InvalidOperationException ex)
        {
            throw new HttpRequestException("Google signing keys are unavailable.", ex);
        }

        var result = await _handler.ValidateTokenAsync(idToken, new TokenValidationParameters
        {
            ValidIssuers = ["https://accounts.google.com", "accounts.google.com"],
            ValidAudience = _options.ClientId,
            IssuerSigningKeys = metadata.SigningKeys,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.FromMinutes(2)
        });

        if (!result.IsValid)
        {
            logger.LogWarning("Google ID token is invalid: {Reason}", result.Exception?.GetType().Name);
            if (result.Exception is SecurityTokenSignatureKeyNotFoundException)
                _metadata.RequestRefresh();
            return null;
        }

        string? Claim(string name) =>
            result.Claims.TryGetValue(name, out var value) ? value?.ToString() : null;

        // The nonce ties the token to the sign-in this client started.
        if (Claim("nonce") != nonce || Claim("sub") is not { Length: > 0 } subject)
            return null;

        bool emailVerified = string.Equals(
            Claim("email_verified"), "true", StringComparison.OrdinalIgnoreCase);

        return new GoogleIdentity(
            subject, emailVerified ? Claim("email") : null, Claim("name"));
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("id_token")] string? IdToken);
}
