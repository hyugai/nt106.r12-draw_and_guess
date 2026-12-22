using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Web;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace auth.tests.support;

// Stands in for Google's HTTP endpoints with its own signing key, so the real
// code exchange and ID token validation run without network access.
internal sealed class FakeGoogle : HttpMessageHandler
{
    public const string ClientId = "test-client.apps.googleusercontent.com";
    public const string ClientSecret = "test-secret";
    public const string Nonce = "test-nonce";

    private readonly RsaSecurityKey _key = NewKey();

    // Claims and token settings of the next ID token.
    public Dictionary<string, object> Claims { get; } = new()
    {
        ["sub"] = "google-1",
        ["name"] = "Nguyễn Hoàng Anh",
        ["email"] = "player@gmail.com",
        ["email_verified"] = true,
        ["nonce"] = Nonce
    };
    public string Issuer { get; set; } = "https://accounts.google.com";
    public string Audience { get; set; } = ClientId;
    public DateTime Expires { get; set; } = DateTime.UtcNow.AddHours(1);
    public bool SignWithUnknownKey { get; set; }
    public HttpStatusCode TokenStatus { get; set; } = HttpStatusCode.OK;

    public Dictionary<string, string?> LastTokenRequest { get; } = [];

    public static RsaSecurityKey NewKey() =>
        new(RSA.Create(2048)) { KeyId = "test-key" };

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        switch (request.RequestUri!.AbsoluteUri)
        {
            case "https://accounts.google.com/.well-known/openid-configuration":
                return Json(new
                {
                    issuer = "https://accounts.google.com",
                    jwks_uri = "https://www.googleapis.com/oauth2/v3/certs"
                });

            case "https://www.googleapis.com/oauth2/v3/certs":
                var rsa = _key.Rsa.ExportParameters(false);
                return Json(new
                {
                    keys = new[]
                    {
                        new
                        {
                            kty = "RSA", use = "sig", alg = "RS256", kid = _key.KeyId,
                            n = Base64UrlEncoder.Encode(rsa.Modulus),
                            e = Base64UrlEncoder.Encode(rsa.Exponent)
                        }
                    }
                });

            case "https://oauth2.googleapis.com/token":
                var form = HttpUtility.ParseQueryString(
                    await request.Content!.ReadAsStringAsync(ct));
                lock (LastTokenRequest)
                    foreach (string? key in form)
                        LastTokenRequest[key!] = form[key];

                return TokenStatus == HttpStatusCode.OK
                    ? Json(new { id_token = CreateIdToken() })
                    : new HttpResponseMessage(TokenStatus);

            default:
                return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }

    private string CreateIdToken() =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            NotBefore = Expires.AddHours(-1),
            IssuedAt = Expires.AddHours(-1),
            Expires = Expires,
            Claims = Claims,
            SigningCredentials = new SigningCredentials(
                SignWithUnknownKey ? NewKey() : _key, SecurityAlgorithms.RsaSha256)
        });

    private static HttpResponseMessage Json(object body) =>
        new(HttpStatusCode.OK) { Content = JsonContent.Create(body) };
}
