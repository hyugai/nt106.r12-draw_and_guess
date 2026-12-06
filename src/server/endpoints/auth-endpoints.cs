using contracts.auth;

namespace server.endpoints;

// Thin transport layer: validate the body exists, delegate to IAuthService,
// translate the result to HTTP. No SQL or hashing here.
public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").AllowAnonymous();

        group.MapPost("/register", async (
            RegisterRequest? request,
            IAuthService auth,
            CancellationToken ct) =>
        {
            if (request is null)
                return Results.Problem(
                    "Thiếu dữ liệu đăng ký.",
                    statusCode: StatusCodes.Status400BadRequest);

            var result = await auth.RegisterAsync(request, ct);

            return result.Error switch
            {
                RegisterError.None when result.Auth is not null =>
                    Results.Ok(result.Auth),
                RegisterError.UsernameTaken =>
                    Results.Problem(result.Message,
                        statusCode: StatusCodes.Status409Conflict),
                _ =>
                    Results.Problem(result.Message,
                        statusCode: StatusCodes.Status400BadRequest)
            };
        });

        group.MapPost("/login", async (
            LoginRequest? request,
            IAuthService auth,
            CancellationToken ct) =>
        {
            if (request is null)
                return Results.Problem(
                    "Thiếu dữ liệu đăng nhập.",
                    statusCode: StatusCodes.Status400BadRequest);

            var result = await auth.LoginAsync(request, ct);

            // Same response for unknown user and wrong password.
            return result is null
                ? Results.Unauthorized()
                : Results.Ok(result);
        });

        return app;
    }
}
