namespace NeLiGames.Application.DTOs;

// Input: data the user can provide to create or update a platform.
public record PlatformInputDto(
    string Name,
    string? Manufacturer,
    int? ReleaseYear);
