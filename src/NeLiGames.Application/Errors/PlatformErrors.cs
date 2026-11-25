using NeLiGames.Application.Common;

namespace NeLiGames.Application.Errors;

// Catalog of the business errors that platform operations can return.
public static class PlatformErrors
{
    public static Error NotFound(int id) =>
        new("Platform.NotFound", $"Platform with id {id} was not found.");

    public static Error NameRequired() =>
        new("Platform.NameRequired", "The platform name is required.");

    public static Error DuplicateName(string name) =>
        new("Platform.DuplicateName", $"A platform named '{name}' already exists.");

    public static Error HasGames(int count) =>
        new("Platform.HasGames", $"The platform cannot be deleted because it has {count} game(s).");
}
