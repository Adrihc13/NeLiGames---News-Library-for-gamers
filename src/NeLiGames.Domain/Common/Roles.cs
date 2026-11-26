namespace NeLiGames.Domain.Common;

// Role names shared by every layer (seeding, authorization policies and views).
// const so they can be used in attributes like [Authorize(Roles = Roles.Admin)].
public static class Roles
{
    public const string User = "User";
    public const string Moderator = "Moderator";
    public const string Admin = "Admin";
}
