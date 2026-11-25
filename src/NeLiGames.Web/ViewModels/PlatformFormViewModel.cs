using NeLiGames.Application.DTOs;

namespace NeLiGames.Web.ViewModels;

// Form model shared by the Create and Edit views.
// Mutable (get; set;) so model binding can fill it from the posted form fields.
public class PlatformFormViewModel
{
    // null when creating a new platform, set when editing an existing one.
    public int? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Manufacturer { get; set; }

    public int? ReleaseYear { get; set; }

    public PlatformInputDto ToInputDto() =>
        new(
            Name,
            Manufacturer,
            ReleaseYear);

    public static PlatformFormViewModel FromDto(PlatformDto dto) =>
        new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Manufacturer = dto.Manufacturer,
            ReleaseYear = dto.ReleaseYear
        };
}
