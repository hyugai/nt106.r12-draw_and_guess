namespace server.endpoints;

// Public home page and privacy policy. Google requires both before the OAuth app can leave Testing
// and accept any Google account. Keep the policy in step with what the auth and history modules store.
public static class SiteEndpoints
{
    private const string RepositoryUrl = "https://github.com/hyugai/nt106.r12-draw_and_guess";

    public static IEndpointRouteBuilder MapSiteEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => Html(HomePage));
        app.MapGet("/privacy", () => Html(PrivacyPage));
        return app;
    }

    private static IResult Html(string page) => Results.Content(page, "text/html; charset=utf-8");

    private static string Layout(string title, string body) => $$"""
        <!DOCTYPE html>
        <html lang="vi">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>{{title}}</title>
        <style>
        body { margin: 0; background: #5b58c9; color: #2b2a7a; font: 17px/1.6 "Segoe UI", system-ui, sans-serif; }
        main { max-width: 680px; margin: 48px auto; padding: 32px; background: #fff; border-radius: 20px; }
        h1 { margin-top: 0; line-height: 1.25; }
        h2 { margin-top: 32px; font-size: 1.2em; }
        a { color: #2f2e94; }
        @media (max-width: 740px) { main { margin: 16px; padding: 24px; } }
        </style>
        </head>
        <body><main>
        {{body}}
        </main></body>
        </html>
        """;

    private static readonly string HomePage = Layout("Draw and Guess", $"""
        <h1>Draw and Guess</h1>
        <p>Game vẽ hình và đoán chữ nhiều người chơi cho Windows, là đồ án môn học NT106.R12.</p>
        <p lang="en">A multiplayer drawing and guessing game for Windows, made as an NT106.R12 course project.
        You can sign in with a game account or with Google. Google sign-in is only used to create your player
        account and recognise you when you come back.</p>
        <p><a href="{RepositoryUrl}/releases/latest">Tải game / Download</a></p>
        <p><a href="/privacy">Chính sách quyền riêng tư / Privacy policy</a></p>
        """);

    private static readonly string PrivacyPage = Layout("Quyền riêng tư – Draw and Guess", $"""
        <h1>Chính sách quyền riêng tư</h1>
        <p>Áp dụng cho game Draw and Guess, đồ án môn học NT106.R12. <a href="#en">English below</a>.</p>
        <h2>Dữ liệu được lưu</h2>
        <ul>
        <li>Tài khoản: tên người chơi, email (nếu có), thời điểm tạo và lần đăng nhập gần nhất. Mật khẩu chỉ được lưu ở dạng băm.</li>
        <li>Nếu đăng nhập bằng Google: mã định danh tài khoản Google, email và tên dùng để đặt tên người chơi. Game không thấy mật khẩu Google và không truy cập Gmail, Drive, danh bạ hay dữ liệu Google nào khác.</li>
        <li>Lịch sử trận: người chơi, điểm số và thời điểm kết thúc.</li>
        </ul>
        <h2>Cách dùng và chia sẻ</h2>
        <p>Dữ liệu chỉ dùng để đăng nhập và chơi game. Người chơi khác thấy tên và điểm của bạn, không thấy email.
        Chúng tôi không bán dữ liệu và không dùng cho quảng cáo. Máy chủ và cơ sở dữ liệu chạy trên dịch vụ lưu trữ Render.</p>
        <h2>Xoá dữ liệu</h2>
        <p>Dữ liệu được giữ đến khi bạn yêu cầu xoá hoặc đồ án ngừng hoạt động. Để yêu cầu xoá hoặc đặt câu hỏi,
        hãy <a href="{RepositoryUrl}/issues">tạo issue trên GitHub</a> và ghi tên người chơi. Issue là công khai, đừng ghi email hay mật khẩu.
        Bạn cũng có thể gỡ quyền của game trong <a href="https://myaccount.google.com/connections">tài khoản Google</a>.</p>

        <section id="en" lang="en">
        <h1>Privacy policy</h1>
        <p>This policy covers the Draw and Guess game, an NT106.R12 course project.</p>
        <h2>What is stored</h2>
        <ul>
        <li>Account: player name, email (if any), creation time and last sign-in time. Passwords are stored only as hashes.</li>
        <li>With Google sign-in: your Google account identifier, your email, and your name, which is used to create your player name. The game never sees your Google password and does not access Gmail, Drive, contacts or any other Google data.</li>
        <li>Match history: players, scores and finish time.</li>
        </ul>
        <h2>Use and sharing</h2>
        <p>The data is used only to sign you in and run the game. Other players see your player name and scores, not your email.
        We do not sell data or use it for advertising. The server and database are hosted on Render.</p>
        <h2>Deletion</h2>
        <p>Data is kept until you ask for its deletion or the project shuts down. To request deletion or ask a question,
        <a href="{RepositoryUrl}/issues">open a GitHub issue</a> with your player name. Issues are public, so do not include your email or password.
        You can also remove the game's access in your <a href="https://myaccount.google.com/connections">Google Account</a>.</p>
        </section>
        """);
}
