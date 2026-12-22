using System.Net;
using System.Net.Http.Json;
using auth.implementation;
using auth.tests.support;
using contracts.auth;
using Microsoft.Extensions.DependencyInjection;

namespace auth.tests.unit;

// Every rejection must happen before the (unreachable) database is touched.
public sealed class GoogleAuthTests
{
    [Theory]
    [InlineData("https://game.example", true)]
    [InlineData("http://localhost:8080", true)]
    [InlineData("http://127.0.0.1:8080", true)]
    [InlineData("http://[::1]:8080", true)]
    [InlineData("http://192.168.1.5:8080", false)]
    [InlineData("http://localhost.example", false)]
    [InlineData("http://127.0.0.1.example", false)]
    public void GoogleTransport_RequiresHttpsOutsideLoopback(string url, bool allowed)
    {
        var uri = new Uri(url);
        Assert.Equal(allowed, GoogleSignInTransport.IsAllowed(uri.Scheme, uri.Host));
    }

    [Theory]
    [InlineData("""{"error":"invalid_client","error_description":"sensitive details"}""", "invalid_client")]
    [InlineData("""{"error":"invalid_grant"}""", "invalid_grant")]
    [InlineData("""{"error":"untrusted identifier"}""", "unknown")]
    [InlineData("""{"error":42}""", "unknown")]
    [InlineData("<html>Error</html>", "unknown")]
    [InlineData("", "unknown")]
    public void LogErrorCode_OnlyIncludesRecognizedOAuthCodes(string body, string expected)
    {
        Assert.Equal(expected, GoogleTokenClient.GetErrorCode(System.Text.Encoding.UTF8.GetBytes(body)));
    }

    private static readonly GoogleLoginRequest Request =
        new("code", "verifier", "http://127.0.0.1:5000/", FakeGoogle.Nonce);

    private static async Task<GoogleLoginResult> LoginAsync(
        FakeGoogle? google, GoogleLoginRequest? request = null)
    {
        await using var services = TestSettings.BuildServices(
            TestSettings.UnreachableDatabase, google: google);
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IGoogleAuthService>()
            .LoginAsync(request ?? Request);
    }

    private static async Task<GoogleIdentity?> ExchangeAsync(FakeGoogle google)
    {
        await using var services = TestSettings.BuildServices(
            TestSettings.UnreachableDatabase, google: google);
        return await services.GetRequiredService<GoogleTokenClient>()
            .ExchangeAsync(Request, CancellationToken.None);
    }

    [Fact]
    public async Task Exchange_ValidCode_ReturnsIdentityAndSendsPkceAndSecret()
    {
        var google = new FakeGoogle();

        var identity = await ExchangeAsync(google);

        Assert.Equal(new GoogleIdentity("google-1", "player@gmail.com", "Nguyễn Hoàng Anh"), identity);
        Assert.Equal("verifier", google.LastTokenRequest["code_verifier"]);
        Assert.Equal(FakeGoogle.ClientSecret, google.LastTokenRequest["client_secret"]);
        Assert.Equal(Request.RedirectUri, google.LastTokenRequest["redirect_uri"]);
    }

    [Fact]
    public async Task Exchange_UnverifiedEmail_IsDropped()
    {
        var google = new FakeGoogle { Claims = { ["email_verified"] = false } };

        Assert.Null((await ExchangeAsync(google))!.Email);
    }

    public static TheoryData<string> InvalidTokens =>
        ["nonce", "issuer", "audience", "expired", "signature", "code"];

    [Theory]
    [MemberData(nameof(InvalidTokens))]
    public async Task Login_InvalidGoogleResponse_IsRejected(string problem)
    {
        var google = new FakeGoogle();
        switch (problem)
        {
            case "nonce": google.Claims["nonce"] = "other"; break;
            case "issuer": google.Issuer = "https://evil.example"; break;
            case "audience": google.Audience = "another-app"; break;
            case "expired": google.Expires = DateTime.UtcNow.AddMinutes(-10); break;
            case "signature": google.SignWithUnknownKey = true; break;
            case "code": google.TokenStatus = HttpStatusCode.BadRequest; break;
        }

        var result = await LoginAsync(google);

        Assert.Equal(GoogleLoginError.Rejected, result.Error);
        Assert.Null(result.Auth);
    }

    [Theory]
    [InlineData("https://evil.example/")]
    [InlineData("http://127.0.0.1.evil.example/")]
    [InlineData("")]
    public async Task Login_NonLoopbackRedirect_IsRejectedWithoutCallingGoogle(string redirectUri)
    {
        var google = new FakeGoogle();

        var result = await LoginAsync(google, Request with { RedirectUri = redirectUri });

        Assert.Equal(GoogleLoginError.Rejected, result.Error);
        Assert.Empty(google.LastTokenRequest);
    }

    [Fact]
    public async Task Login_GoogleDown_ReportsUnavailable()
    {
        var result = await LoginAsync(
            new FakeGoogle { TokenStatus = HttpStatusCode.ServiceUnavailable });

        Assert.Equal(GoogleLoginError.GoogleUnavailable, result.Error);
    }

    [Fact]
    public async Task Endpoints_WithoutCredentials_ReportGoogleSignInOff()
    {
        await using var host = await AuthTestHost.StartAsync(TestSettings.UnreachableDatabase);

        var config = await host.Client.GetFromJsonAsync<GoogleSignInConfig>("/api/auth/google/config");
        var login = await host.Client.PostAsJsonAsync("/api/auth/google/login", Request);

        Assert.Null(config!.ClientId);
        Assert.Equal(HttpStatusCode.BadRequest, login.StatusCode);
    }

    [Theory]
    [InlineData("Nguyễn Hoàng Anh", "Nguyen_Hoang_Anh")]
    [InlineData("Đỗ  Đạt", "Do_Dat")]
    [InlineData("Alexander Maximilian Smith", "Alexander_Maximilian")]
    public void CreateBaseUsername_KeepsReadableName(string name, string expected) =>
        Assert.Equal(expected, GoogleAuthService.CreateBaseUsername(name));

    [Theory]
    [InlineData(null)]
    [InlineData("An")]
    [InlineData("山田太郎")]
    [InlineData("123 Player")]
    public void CreateBaseUsername_UnusableName_FallsBackToValidUsername(string? name)
    {
        string username = GoogleAuthService.CreateBaseUsername(name);

        Assert.StartsWith("player_", username);
        Assert.Null(AuthValidator.ValidateUsername(username));
    }
}
