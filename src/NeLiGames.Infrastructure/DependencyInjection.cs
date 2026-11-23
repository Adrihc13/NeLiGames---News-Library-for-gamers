using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NeLiGames.Application.Interfaces;
using NeLiGames.Infrastructure.Persistence;
using NeLiGames.Infrastructure.Persistence.Seed;

namespace NeLiGames.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        EnsureSqliteDirectoryExists(connectionString);

        var feedWithSeedSampleData = bool.TryParse(configuration["Database:SeedSampleData"], out var seed) && seed;

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlite(connectionString);

            if (feedWithSeedSampleData)
            {
                ConfigureSampleDataSeeding(options);
            }
        });

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    // Sample data is only seeded when enabled in configuration (Database:SeedSampleData),
    // so production databases never receive demo data by default.
    private static void ConfigureSampleDataSeeding(DbContextOptionsBuilder options)
    {
        options
            .UseSeeding((context, _) => DataSeeder.Seed(context))
            .UseAsyncSeeding((context, _, cancellationToken) => DataSeeder.SeedAsync(context, cancellationToken));
    }

    // SQLite creates the database file but not its folder, so make sure the folder exists.
    private static void EnsureSqliteDirectoryExists(string connectionString)
    {
        var dataSource = new SqliteConnectionStringBuilder(connectionString).DataSource;
        var directory = Path.GetDirectoryName(Path.GetFullPath(dataSource));

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
