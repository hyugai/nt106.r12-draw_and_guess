using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using contracts.auth;
using contracts.history;

namespace Draw___Guess.Networking;

internal sealed class ServerRequestException(string message, HttpStatusCode? status = null) : Exception(message)
{
    public HttpStatusCode? Status { get; } = status;

    public static string Describe(Exception exception) => exception switch
    {
        ServerRequestException api => api.Message,
        Microsoft.AspNetCore.SignalR.HubException hub => DescribeHubError(hub.Message),
        TimeoutException or OperationCanceledException => "Máy chủ phản hồi quá chậm. Vui lòng thử lại.",
        _ => GenericError
    };

    private const string GenericError = "Không thể hoàn tất yêu cầu tới máy chủ. Vui lòng thử lại.";

    // SignalR puts an English prefix before the message that the server wrote for the player.
    private static string DescribeHubError(string message)
    {
        const string marker = "HubException: ";
        var start = message.IndexOf(marker, StringComparison.Ordinal);
        if (start >= 0)
            return message[(start + marker.Length)..];
        return message.StartsWith("An unexpected error occurred", StringComparison.Ordinal) ? GenericError : message;
    }
}

internal sealed class ServerApi : IDisposable
{
    private const string FallbackServerUrl = "https://draw-and-guess-server-ty96.onrender.com";
    private static readonly string DefaultServerUrl = typeof(ServerApi).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == "DefaultServerUrl" && !string.IsNullOrWhiteSpace(a.Value))
        ?.Value ?? FallbackServerUrl;
    private readonly HttpClient _http;

    public ServerApi() : this(Environment.GetEnvironmentVariable("DRAW_GUESS_SERVER_URL")) { }

    internal ServerApi(string? configured)
    {
        if (string.IsNullOrWhiteSpace(configured))
            configured = DefaultServerUrl;

        if (!Uri.TryCreate(configured.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var address) ||
            address.Scheme is not ("http" or "https") || string.IsNullOrEmpty(address.Host) ||
            address.Query.Length != 0 || address.Fragment.Length != 0 || address.UserInfo.Length != 0)
            throw new ServerRequestException("DRAW_GUESS_SERVER_URL phải là địa chỉ HTTP hoặc HTTPS hợp lệ.");

        BaseAddress = address;
        // Render's free tier may take 20-60s to wake from idle on the first request.
        // Never forward a login request or its verifier to a redirect target.
        _http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            { BaseAddress = address, Timeout = TimeSpan.FromSeconds(60) };
    }

    public Uri BaseAddress { get; }

    public Task<AuthResult> LoginAsync(string username, string password)
        => SendAsync<AuthResult>(new HttpRequestMessage(HttpMethod.Post, "api/auth/login")
        {
            Content = JsonContent.Create(new LoginRequest(username, password))
        });

    public Task<AuthResult> RegisterAsync(string username, string password, string? email)
        => SendAsync<AuthResult>(new HttpRequestMessage(HttpMethod.Post, "api/auth/register")
        {
            Content = JsonContent.Create(new RegisterRequest(username, password, email))
        });

    public bool AllowsGoogleSignIn =>
        GoogleSignInTransport.IsAllowed(BaseAddress.Scheme, BaseAddress.Host);

    public async Task<string?> GetGoogleClientIdAsync()
    {
        if (!AllowsGoogleSignIn)
            return null;

        try
        {
            var config = await SendAsync<GoogleSignInConfig>(
                new HttpRequestMessage(HttpMethod.Get, "api/auth/google/config")).ConfigureAwait(false);
            return string.IsNullOrWhiteSpace(config.ClientId) ? null : config.ClientId;
        }
        catch (ServerRequestException exception) when (exception.Status == HttpStatusCode.NotFound)
        {
            return null; // Earlier servers have no Google endpoint.
        }
    }

    public Task<AuthResult> LoginWithGoogleAsync(GoogleLoginRequest login)
    {
        if (!AllowsGoogleSignIn)
            throw new ServerRequestException("Đăng nhập Google từ máy khác cần HTTPS.");

        return SendAsync<AuthResult>(new HttpRequestMessage(HttpMethod.Post, "api/auth/google/login")
        {
            Content = JsonContent.Create(login)
        });
    }

    public Task<MatchSummary[]> GetMatchesAsync(AuthResult session, int page, int pageSize)
        => SendAsync<MatchSummary[]>(AuthorizedGet($"api/history/matches?page={page}&pageSize={pageSize}", session));

    public Task<MatchDetails> GetMatchAsync(AuthResult session, Guid matchId)
        => SendAsync<MatchDetails>(AuthorizedGet($"api/history/matches/{matchId}", session));

    private static HttpRequestMessage AuthorizedGet(string path, AuthResult session)
        => new(HttpMethod.Get, path)
        {
            Headers = { Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken) }
        };

    private async Task<T> SendAsync<T>(HttpRequestMessage request)
    {
        using (request)
        using (var response = await _http.SendAsync(request).ConfigureAwait(false))
        {
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<T>().ConfigureAwait(false)
                    ?? throw new ServerRequestException("Máy chủ trả về dữ liệu trống.");

            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict or HttpStatusCode.BadGateway)
            {
                var message = response.StatusCode switch
                {
                    HttpStatusCode.Conflict => "Tên tài khoản đã tồn tại.",
                    HttpStatusCode.BadGateway => "Máy chủ không thể xử lý yêu cầu. Vui lòng thử lại.",
                    _ => "Thông tin không hợp lệ."
                };
                if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
                {
                    var problem = await response.Content.ReadFromJsonAsync<JsonElement>().ConfigureAwait(false);
                    if (problem.TryGetProperty("detail", out var detail) &&
                        detail.ValueKind == JsonValueKind.String && detail.GetString() is { Length: > 0 } description)
                        message = description;
                }
                throw new ServerRequestException(message, response.StatusCode);
            }

            var error = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => request.Headers.Authorization is null
                    ? "Tài khoản hoặc mật khẩu không đúng." : "Phiên đăng nhập đã hết hạn.",
                HttpStatusCode.NotFound => "Không tìm thấy kết quả trận đấu.",
                HttpStatusCode.TooManyRequests => "Bạn thử quá nhiều lần. Vui lòng đợi 1 phút rồi thử lại.",
                _ => "Máy chủ không thể xử lý yêu cầu. Vui lòng thử lại."
            };
            throw new ServerRequestException(error, response.StatusCode);
        }
    }

    public void Dispose() => _http.Dispose();
}
