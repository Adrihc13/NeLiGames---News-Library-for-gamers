using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NeLiGames.Domain.Common;

namespace NeLiGames.Infrastructure.Identity;

// Creates the development admin user from configuration. Idempotent: it does nothing
// if the user already exists, so it is safe to run on every startup.
public static class AdminUserSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        ILogger logger)
    {
        var options = services.GetRequiredService<IConfiguration>()
            .GetSection(SeedAdminOptions.SectionName)
            .Get<SeedAdminOptions>();

        if (options is null || !options.IsComplete)
        {
            logger.LogWarning(
                "Development admin user not created: set SeedAdmin:Email, SeedAdmin:UserName " +
                "and SeedAdmin:Password (the password with dotnet user-secrets).");
            return;
        }

        // UserManager hashes the password and validates it against the Identity password rules.
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        if (await userManager.FindByEmailAsync(options.Email!) is not null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = options.UserName,
            Email = options.Email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(admin, options.Password!);

        if (!createResult.Succeeded)
        {
            // Never log the password itself, only why it was rejected.
            logger.LogError(
                "Could not create the development admin user: {Errors}",
                string.Join(" ", createResult.Errors.Select(error => error.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, Roles.Admin);

        logger.LogInformation("Development admin user '{UserName}' created.", admin.UserName);
    }
}
