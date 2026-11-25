namespace NeLiGames.Application.DTOs;

// Output: game data returned to the presentation layer, including its platform name.
public record GameDto(
    int Id,
    string Title,
    DateOnly? ReleaseDate,
    string? CoverUrl,
    string? Summary,
    int PlatformId,
    string PlatformName);
