namespace NeLiGames.Domain.Common;

// Authorization policy names: permissions expressed as "what can be done", not "which role".
// Which roles each policy accepts is defined in one place (Infrastructure, AddIdentityServices),
// so changing a permission never requires touching controllers or views.
public static class Policies
{
    // Create and edit platforms and games.
    public const string CanManageCatalog = "CanManageCatalog";

    // Delete platforms and games.
    public const string CanDeleteCatalog = "CanDeleteCatalog";
}
