using Microsoft.Extensions.DependencyInjection;

namespace draw_and_guess.auth;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services)
    {
        return services;
    }
}
