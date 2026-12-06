using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Draw___Guess.Networking;

namespace client.tests;

public class HttpAuthServiceTests
{
    private const string AuthJson =
        """{"userId":"6f1c2b9e-0a3d-4c55-9b0e-2d1f0c9a7e11","username":"hoanganh","accessToken":"jwt.token.value","expiresAt":"2030-01-01T00:00:00+00:00"}""";

    [Fact]
    public async Task LoginAsync_Ok_PostsCredentialsAndReturnsSession()
    {
        var handler = new StubHandler(HttpStatusCode.OK, AuthJson);
        var auth = CreateService(handler);

        var result = await auth.LoginAsync("  hoanganh ", "Secret123");

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Session);
        Assert.Equal("hoanganh", result.Session!.Username);
        Assert.Equal("jwt.token.value", result.Session.AccessToken);
        Assert.Equal(Guid.Parse("6f1c2b9e-0a3d-4c55-9b0e-2d1f0c9a7e11"), result.Session.UserId);

        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("http://server.test/api/auth/login", handler.RequestUri?.ToString());
        using var body = JsonDocument.Parse(handler.Body!);
        Assert.Equal("hoanganh", body.RootElement.GetProperty("username").GetString());
        Assert.Equal("Secret123", body.RootElement.GetProperty("password").GetString());
    }

    [Fact]
    public async Task LoginAsync_Unauthorized_ReturnsWrongCredentialsMessage()
    {
        var auth = CreateService(new StubHandler(HttpStatusCode.Unauthorized, ""));

        var result = await auth.LoginAsync("hoanganh", "wrong");

        Assert.False(result.Succeeded);
        Assert.Null(result.Session);
        Assert.Equal("Tài khoản hoặc mật khẩu không đúng!", result.ErrorMessage);
    }

    [Theory]
    [InlineData("", "Secret123")]
    [InlineData("hoanganh", "")]
    public async Task LoginAsync_MissingInput_DoesNotCallServer(string user, string pass)
    {
        var handler = new StubHandler(HttpStatusCode.OK, AuthJson);
        var auth = CreateService(handler);

        var result = await auth.LoginAsync(user, pass);

        Assert.False(result.Succeeded);
        Assert.Null(handler.RequestUri);
    }

    [Fact]
    public async Task RegisterAsync_Ok_PostsEmailAndReturnsSession()
    {
        var handler = new StubHandler(HttpStatusCode.OK, AuthJson);
        var auth = CreateService(handler);

        var result = await auth.RegisterAsync("hoanganh", " a@uit.edu.vn ", "Secret123");

        Assert.True(result.Succeeded);
        Assert.Equal("http://server.test/api/auth/register", handler.RequestUri?.ToString());
        using var body = JsonDocument.Parse(handler.Body!);
        Assert.Equal("a@uit.edu.vn", body.RootElement.GetProperty("email").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict, "Tên đăng nhập đã tồn tại.")]
    [InlineData(HttpStatusCode.BadRequest, "Mật khẩu cần ít nhất 1 chữ in hoa và 1 chữ số.")]
    public async Task RegisterAsync_ProblemResponse_ShowsServerMessage(HttpStatusCode status, string detail)
    {
        string problem = JsonSerializer.Serialize(new { title = "x", status = (int)status, detail });
        var auth = CreateService(new StubHandler(status, problem, "application/problem+json"));

        var result = await auth.RegisterAsync("hoanganh", "a@uit.edu.vn", "secret");

        Assert.False(result.Succeeded);
        Assert.Equal(detail, result.ErrorMessage);
    }

    [Fact]
    public async Task LoginAsync_ServerUnreachable_ReturnsConnectionMessage()
    {
        var auth = CreateService(new StubHandler(new HttpRequestException("refused")));

        var result = await auth.LoginAsync("hoanganh", "Secret123");

        Assert.False(result.Succeeded);
        Assert.Contains("Không kết nối được tới server", result.ErrorMessage);
    }

    [Fact]
    public async Task LoginAsync_Timeout_ReturnsNoResponseMessage()
    {
        var auth = CreateService(new StubHandler(new TaskCanceledException()));

        var result = await auth.LoginAsync("hoanganh", "Secret123");

        Assert.False(result.Succeeded);
        Assert.Contains("không phản hồi", result.ErrorMessage);
    }

    [Fact]
    public async Task LoginAsync_EndpointMissing_ReturnsNotEnabledMessage()
    {
        var auth = CreateService(new StubHandler(HttpStatusCode.NotFound, ""));

        var result = await auth.LoginAsync("hoanganh", "Secret123");

        Assert.False(result.Succeeded);
        Assert.Contains("/api/auth", result.ErrorMessage);
    }

    [Fact]
    public async Task ForgotPassword_IsNotSupportedByServer()
    {
        var auth = CreateService(new StubHandler(HttpStatusCode.OK, ""));

        await Assert.ThrowsAsync<NotSupportedException>(() => auth.SendOtpAsync("a@uit.edu.vn"));
    }

    [Theory]
    [InlineData(null, "http://localhost:8080/")]
    [InlineData("  ", "http://localhost:8080/")]
    [InlineData("http://localhost:5082", "http://localhost:5082/")]
    [InlineData("https://game.example.com/", "https://game.example.com/")]
    [InlineData("not a url", "http://localhost:8080/")]
    [InlineData("ftp://host", "http://localhost:8080/")]
    public void ResolveServerUrl_NormalizesValue(string? configured, string expected)
    {
        Assert.Equal(expected, HttpAuthService.ResolveServerUrl(configured).ToString());
    }

    private static HttpAuthService CreateService(StubHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://server.test/") });

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _content;
        private readonly string _mediaType;
        private readonly Exception? _error;

        public StubHandler(HttpStatusCode status, string content, string mediaType = "application/json")
        {
            _status = status;
            _content = content;
            _mediaType = mediaType;
        }

        public StubHandler(Exception error) : this(HttpStatusCode.OK, "") => _error = error;

        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

            if (_error != null)
                throw _error;

            return new HttpResponseMessage(_status)
            {
                Content = new StringContent(_content, Encoding.UTF8, _mediaType)
            };
        }
    }
}
