namespace NeLiGames.Application.DTOs;

// Output: platform data returned to the presentation layer.
public record PlatformDto(
    int Id,
    string Name,
    string? Manufacturer,
    int? ReleaseYear,
    int GameCount);
