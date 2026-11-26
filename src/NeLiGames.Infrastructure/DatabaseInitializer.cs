using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NeLiGames.Infrastructure.Identity;
using NeLiGames.Infrastructure.Persistence;

namespace NeLiGames.Infrastructure;

public static class DatabaseInitializer
{
    // Applies pending migrations (EF Core then runs the sample data seeding configured in
    // AddInfrastructure()) and creates the development admin user if it is configured.
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        // The DbContext is scoped and there is no HTTP request at startup, so create a scope manually.
        using var scope = services.CreateScope();
        var scopedServices = scope.ServiceProvider;

        var context = scopedServices.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var logger = scopedServices.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(DatabaseInitializer).FullName!);

        await AdminUserSeeder.SeedAsync(scopedServices, logger);
    }
}
