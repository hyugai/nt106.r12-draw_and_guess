using Microsoft.Extensions.DependencyInjection;

namespace auth;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services)
    {
        return services;
    }
}
