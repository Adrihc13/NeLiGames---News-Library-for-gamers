using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Common;
using NeLiGames.Infrastructure.Identity;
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

    // Registers ASP.NET Core Identity (UserManager, SignInManager, RoleManager and the
    // authentication cookie) using the same database through ApplicationDbContext.
    // Web-specific cookie settings (login/access denied paths) are configured in Web.
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                // Locks the account for 5 minutes after 5 failed login attempts (brute-force protection).
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;

                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = ApplicationUser.AllowedUserNameCharacters;

                // No email confirmation until notification emails are added (phase 8).
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // Single place where permissions are mapped to roles.
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.CanManageCatalog, policy => policy.RequireRole(Roles.Admin, Roles.Moderator))
            .AddPolicy(Policies.CanDeleteCatalog, policy => policy.RequireRole(Roles.Admin));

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
