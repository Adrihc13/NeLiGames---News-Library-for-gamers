using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NeLiGames.Infrastructure.Persistence;

namespace NeLiGames.Infrastructure;

public static class DatabaseInitializer
{
    // Applies pending migrations; EF Core then runs the seeding configured in AddInfrastructure().
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        // The DbContext is scoped and there is no HTTP request at startup, so create a scope manually.
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();
    }
}
