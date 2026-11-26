namespace NeLiGames.Infrastructure.Identity;

// Strongly typed view of the "SeedAdmin" configuration section.
// Email and UserName come from appsettings.Development.json; Password from User Secrets.
public class SeedAdminOptions
{
    public const string SectionName = "SeedAdmin";

    public string? Email { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }

    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(Email)
        && !string.IsNullOrWhiteSpace(UserName)
        && !string.IsNullOrWhiteSpace(Password);
}
