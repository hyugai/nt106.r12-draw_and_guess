using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using contracts.auth;

namespace Draw___Guess.Networking;

/// <summary>
/// Đăng nhập Google cho ứng dụng desktop (OAuth 2.0 + PKCE): mở trình duyệt mặc định,
/// nhận mã xác thực qua một cổng tạm trên 127.0.0.1. Xác minh 2 bước do Google xử lý
/// trong trình duyệt; app không bao giờ thấy mật khẩu Google.
/// </summary>
internal static class GoogleSignIn
{
    private const string AuthorizeUrl = "https://accounts.google.com/o/oauth2/v2/auth";

    public static async Task<GoogleLoginRequest> AuthorizeAsync(
        string clientId, Action<Uri> openBrowser, CancellationToken ct)
    {
        string state = RandomToken();
        string nonce = RandomToken();
        string verifier = RandomToken();
        string challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

        string redirectUri = $"http://127.0.0.1:{FindFreePort()}/";
        using var listener = new HttpListener();
        listener.Prefixes.Add(redirectUri);
        listener.Start();

        openBrowser(new Uri(AuthorizeUrl +
            "?response_type=code" +
            "&client_id=" + Uri.EscapeDataString(clientId) +
            "&redirect_uri=" + Uri.EscapeDataString(redirectUri) +
            "&scope=" + Uri.EscapeDataString("openid email profile") +
            "&state=" + state +
            "&nonce=" + nonce +
            "&code_challenge=" + challenge +
            "&code_challenge_method=S256" +
            "&prompt=select_account"));

        while (true)
        {
            var context = await listener.GetContextAsync().WaitAsync(ct).ConfigureAwait(false);
            var query = context.Request.QueryString;

            // Bỏ qua favicon và mọi yêu cầu không thuộc lần đăng nhập này.
            if (query["state"] != state)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                context.Response.Close();
                continue;
            }

            string? code = query["code"];
            bool succeeded = !string.IsNullOrEmpty(code);
            await RespondAsync(context.Response, succeeded
                ? "Đã xác thực với Google. Bạn có thể đóng tab này và quay lại Draw &amp; Guess."
                : "Đăng nhập Google chưa hoàn tất. Hãy quay lại Draw &amp; Guess để thử lại.")
                .ConfigureAwait(false);

            return succeeded
                ? new GoogleLoginRequest(code!, verifier, redirectUri, nonce)
                : throw new ServerRequestException("Bạn chưa cho phép đăng nhập bằng Google.");
        }
    }

    public static void OpenDefaultBrowser(Uri url) =>
        Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true })?.Dispose();

    private static async Task RespondAsync(HttpListenerResponse response, string message)
    {
        byte[] html = Encoding.UTF8.GetBytes(
            "<!doctype html><html lang=\"vi\"><meta charset=\"utf-8\"><title>Draw &amp; Guess</title>" +
            "<body style=\"font:18px 'Segoe UI',sans-serif;text-align:center;margin-top:20vh;color:#2a2a7a\">" +
            $"<p>{message}</p></body></html>");
        try
        {
            response.ContentType = "text/html; charset=utf-8";
            response.ContentLength64 = html.Length;
            await response.OutputStream.WriteAsync(html).ConfigureAwait(false);
            response.Close();
        }
        catch (HttpListenerException)
        {
            // Trình duyệt đã đóng tab: mã xác thực vẫn dùng được.
        }
    }

    private static int FindFreePort()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        return ((IPEndPoint)probe.LocalEndpoint).Port;
    }

    private static string RandomToken() => Base64Url(RandomNumberGenerator.GetBytes(32));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
