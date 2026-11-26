using Microsoft.AspNetCore.Identity;

namespace NeLiGames.Infrastructure.Identity;

// Application user stored by ASP.NET Core Identity (AspNetUsers table).
// It lives in Infrastructure so Domain stays free of Identity dependencies:
// domain entities (CollectionItem, Review) will reference users only by their UserId.
//
// IdentityUser already provides Id, UserName (public nickname), Email, PasswordHash,
// lockout fields, etc. Custom profile properties can be added here later.
public class ApplicationUser : IdentityUser
{
    // User name rules, shared by the Identity options and the registration form.
    public const int UserNameMinLength = 3;
    public const int UserNameMaxLength = 30;

    // No '@' (or '+'): a user name can never look like an email address,
    // so the login can tell "email or user name" apart without ambiguity.
    public const string AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._";
}
