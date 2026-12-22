using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using contracts.auth;
using Draw___Guess.Networking;

namespace client.tests;

public sealed class GoogleSignInTests
{
    private static readonly HttpClient Browser = new();

    // Bắt đầu đăng nhập và trả về các tham số trong URL Google mà app định mở.
    private static (Task<GoogleLoginRequest> Login, System.Collections.Specialized.NameValueCollection Query)
        Start(CancellationToken ct = default)
    {
        Uri? opened = null;
        var login = GoogleSignIn.AuthorizeAsync("client-id", url => opened = url, ct);
        Assert.StartsWith("https://accounts.google.com/", opened!.AbsoluteUri);
        return (login, HttpUtility.ParseQueryString(opened.Query));
    }

    [Fact]
    public async Task Authorize_ReturnsCodeWithMatchingPkceAndNonce()
    {
        var (login, query) = Start();

        var page = await Browser.GetAsync($"{query["redirect_uri"]}?code=abc%2F1&state={query["state"]}");
        var result = await login;

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal("abc/1", result.Code);
        Assert.Equal(query["redirect_uri"], result.RedirectUri);
        Assert.Equal(query["nonce"], result.Nonce);
        Assert.Equal("client-id", query["client_id"]);
        Assert.Equal("S256", query["code_challenge_method"]);
        string challenge = Convert.ToBase64String(SHA256.HashData(Encoding.ASCII.GetBytes(result.CodeVerifier)))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        Assert.Equal(challenge, query["code_challenge"]);
    }

    [Fact]
    public async Task Authorize_IgnoresRequestsWithWrongState()
    {
        var (login, query) = Start();

        var forged = await Browser.GetAsync($"{query["redirect_uri"]}?code=evil&state=wrong");
        Assert.Equal(HttpStatusCode.NotFound, forged.StatusCode);
        Assert.False(login.IsCompleted);

        await Browser.GetAsync($"{query["redirect_uri"]}?code=good&state={query["state"]}");
        Assert.Equal("good", (await login).Code);
    }

    [Fact]
    public async Task Authorize_UserDenied_Throws()
    {
        var (login, query) = Start();

        await Browser.GetAsync($"{query["redirect_uri"]}?error=access_denied&state={query["state"]}");

        await Assert.ThrowsAsync<ServerRequestException>(() => login);
    }

    [Fact]
    public async Task Authorize_Cancelled_StopsListening()
    {
        using var cancel = new CancellationTokenSource();
        var (login, query) = Start(cancel.Token);

        cancel.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => login);
        await Assert.ThrowsAsync<HttpRequestException>(() => Browser.GetAsync(query["redirect_uri"]));
    }
}
