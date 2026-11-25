using Microsoft.Extensions.DependencyInjection;
using NeLiGames.Application.Interfaces;
using NeLiGames.Application.Services;

namespace NeLiGames.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Scoped: one instance per HTTP request, sharing the request's DbContext.
        services.AddScoped<IPlatformService, PlatformService>();
        services.AddScoped<IGameService, GameService>();

        return services;
    }
}
