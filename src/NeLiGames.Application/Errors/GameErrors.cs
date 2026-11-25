using NeLiGames.Application.Common;

namespace NeLiGames.Application.Errors;

// Catalog of the business errors that game operations can return.
public static class GameErrors
{
    public static Error NotFound(int id) =>
        new("Game.NotFound", $"Game with id {id} was not found.");

    public static Error TitleRequired() =>
        new("Game.TitleRequired", "The game title is required.");

    public static Error TitleTooLong(int maxLength) =>
        new("Game.TitleTooLong", $"The game title cannot exceed {maxLength} characters.");

    public static Error CoverUrlTooLong(int maxLength) =>
        new("Game.CoverUrlTooLong", $"The cover URL cannot exceed {maxLength} characters.");

    public static Error InvalidCoverUrl() =>
        new("Game.InvalidCoverUrl", "The cover URL must be an absolute http or https address.");

    public static Error InvalidReleaseDate(int minYear, int maxYear) =>
        new("Game.InvalidReleaseDate", $"The release date must be between the years {minYear} and {maxYear}.");

    public static Error PlatformNotFound(int platformId) =>
        new("Game.PlatformNotFound", $"Platform with id {platformId} was not found.");
}
