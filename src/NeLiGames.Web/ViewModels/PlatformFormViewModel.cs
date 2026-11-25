using System.ComponentModel.DataAnnotations;
using NeLiGames.Application.DTOs;
using NeLiGames.Domain.Common;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Web.ViewModels;

// Form model shared by the Create and Edit views.
// Mutable (get; set;) so model binding can fill it from the posted form fields.
// The validation attributes drive both the server check (ModelState) and the browser check
// (the tag helpers render them as data-val-* attributes for jQuery Validation).
public class PlatformFormViewModel
{
    // null when creating a new platform, set when editing an existing one.
    public int? Id { get; set; }

    [Display(Name = "Name")]
    [Required(ErrorMessage = "The name is required.")]
    [StringLength(Platform.NameMaxLength, ErrorMessage = "The name cannot exceed {1} characters.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Manufacturer")]
    [StringLength(Platform.ManufacturerMaxLength, ErrorMessage = "The manufacturer cannot exceed {1} characters.")]
    public string? Manufacturer { get; set; }

    [Display(Name = "Release year")]
    [Range(ReleaseYearLimits.Min, ReleaseYearLimits.Max, ErrorMessage = "The release year must be between {1} and {2}.")]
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
