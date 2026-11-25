namespace NeLiGames.Application.DTOs;

// Input: data the user can provide to create or update a game.
public record GameInputDto(
    string Title,
    DateOnly? ReleaseDate,
    string? CoverUrl,
    string? Summary,
    int PlatformId);
