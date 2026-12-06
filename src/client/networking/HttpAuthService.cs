using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Draw___Guess.Services;
using Draw___Guess.Session;

namespace Draw___Guess.Networking;

/// <summary>
/// IAuthService gọi REST API của server:
///   POST /api/auth/login    { username, password }          → 200 AuthResult | 401
///   POST /api/auth/register { username, password, email? }  → 200 AuthResult | 400 | 409
/// Địa chỉ server lấy từ biến môi trường DRAWGUESS_SERVER_URL
/// (mặc định http://localhost:8080, cổng của docker compose).
/// </summary>
public sealed class HttpAuthService : IAuthService, IDisposable
{
    public const string ServerUrlVariable = "DRAWGUESS_SERVER_URL";
    public const string DefaultServerUrl = "http://localhost:8080/";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly bool _ownsClient;

    public HttpAuthService()
        : this(new HttpClient
        {
            BaseAddress = ResolveServerUrl(Environment.GetEnvironmentVariable(ServerUrlVariable)),
            Timeout = TimeSpan.FromSeconds(10)
        }, ownsClient: true)
    {
    }

    public HttpAuthService(HttpClient http) : this(http, ownsClient: false)
    {
    }

    private HttpAuthService(HttpClient http, bool ownsClient)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _ownsClient = ownsClient;
    }

    public Uri? ServerUrl => _http.BaseAddress;

    public static Uri ResolveServerUrl(string? configured)
    {
        string url = string.IsNullOrWhiteSpace(configured) ? DefaultServerUrl : configured.Trim();
        if (!url.EndsWith('/'))
            url += "/";

        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : new Uri(DefaultServerUrl);
    }

    public Task<AuthOutcome> LoginAsync(string user, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
            return Task.FromResult(AuthOutcome.Fail("Vui lòng nhập đầy đủ tài khoản và mật khẩu."));

        return SendAsync("api/auth/login", new LoginBody(user.Trim(), pass));
    }

    public Task<AuthOutcome> RegisterAsync(string user, string email, string pass)
    {
        string? trimmedEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        return SendAsync("api/auth/register", new RegisterBody(user?.Trim() ?? "", pass ?? "", trimmedEmail));
    }

    // Server chưa có API quên mật khẩu / OTP.
    public Task SendOtpAsync(string email) =>
        throw new NotSupportedException("Server chưa hỗ trợ chức năng quên mật khẩu.");

    public Task<bool> ResetPasswordAsync(string email, string otp, string newPass) =>
        throw new NotSupportedException("Server chưa hỗ trợ chức năng quên mật khẩu.");

    private async Task<AuthOutcome> SendAsync<TBody>(string path, TBody body)
    {
        try
        {
            using var response = await _http.PostAsJsonAsync(path, body, JsonOptions).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content
                    .ReadFromJsonAsync<AuthResultBody>(JsonOptions).ConfigureAwait(false);

                if (result is null || string.IsNullOrWhiteSpace(result.AccessToken))
                    return AuthOutcome.Fail("Phản hồi từ server không hợp lệ.");

                return AuthOutcome.Success(new AuthSession(
                    result.UserId, result.Username, result.AccessToken, result.ExpiresAt));
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return AuthOutcome.Fail("Tài khoản hoặc mật khẩu không đúng!");

            string? detail = await ReadProblemDetailAsync(response).ConfigureAwait(false);
            return AuthOutcome.Fail(response.StatusCode switch
            {
                HttpStatusCode.Conflict => detail ?? "Tài khoản đã tồn tại.",
                HttpStatusCode.BadRequest => detail ?? "Thông tin không hợp lệ.",
                HttpStatusCode.NotFound => "Server chưa bật chức năng đăng nhập (không tìm thấy /api/auth).",
                _ => $"Server gặp lỗi ({(int)response.StatusCode}). Vui lòng thử lại sau."
            });
        }
        catch (TaskCanceledException)
        {
            return AuthOutcome.Fail("Server không phản hồi. Vui lòng thử lại sau.");
        }
        catch (HttpRequestException)
        {
            return AuthOutcome.Fail($"Không kết nối được tới server ({_http.BaseAddress}). Kiểm tra server đã chạy chưa.");
        }
        catch (JsonException)
        {
            return AuthOutcome.Fail("Phản hồi từ server không hợp lệ.");
        }
    }

    private static async Task<string?> ReadProblemDetailAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content
                .ReadFromJsonAsync<ProblemBody>(JsonOptions).ConfigureAwait(false);
            return string.IsNullOrWhiteSpace(problem?.Detail) ? null : problem.Detail;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return null;
        }
    }

    public void Dispose()
    {
        if (_ownsClient)
            _http.Dispose();
    }

    // Bản sao JSON của contracts.auth (client chưa tham chiếu project contracts).
    private sealed record LoginBody(string Username, string Password);
    private sealed record RegisterBody(string Username, string Password, string? Email);
    private sealed record AuthResultBody(Guid UserId, string Username, string AccessToken, DateTimeOffset ExpiresAt);
    private sealed record ProblemBody(string? Title, string? Detail, int? Status);
}
