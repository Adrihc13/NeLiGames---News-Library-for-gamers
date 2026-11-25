using NeLiGames.Application.Common;

namespace NeLiGames.Application.Errors;

// Catalog of the business errors that platform operations can return.
public static class PlatformErrors
{
    public static Error NotFound(int id) =>
        new("Platform.NotFound", $"Platform with id {id} was not found.");

    public static Error NameRequired() =>
        new("Platform.NameRequired", "The platform name is required.");

    public static Error NameTooLong(int maxLength) =>
        new("Platform.NameTooLong", $"The platform name cannot exceed {maxLength} characters.");

    public static Error DuplicateName(string name) =>
        new("Platform.DuplicateName", $"A platform named '{name}' already exists.");

    public static Error ManufacturerTooLong(int maxLength) =>
        new("Platform.ManufacturerTooLong", $"The manufacturer cannot exceed {maxLength} characters.");

    public static Error InvalidReleaseYear(int min, int max) =>
        new("Platform.InvalidReleaseYear", $"The release year must be between {min} and {max}.");

    public static Error HasGames(int count) =>
        new("Platform.HasGames", $"The platform cannot be deleted because it has {count} game(s).");
}
