using NeLiGames.Application.Common;

namespace NeLiGames.Application.Errors;

// Catalog of the business errors that game operations can return.
public static class GameErrors
{
    public static Error NotFound(int id) =>
        new("Game.NotFound", $"Game with id {id} was not found.");

    public static Error TitleRequired() =>
        new("Game.TitleRequired", "The game title is required.");

    public static Error PlatformNotFound(int platformId) =>
        new("Game.PlatformNotFound", $"Platform with id {platformId} was not found.");
}
