using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeLiGames.Application.DTOs;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Web.ViewModels;

// Form model shared by the Create and Edit views.
public class GameFormViewModel
{
    // null when creating a new game, set when editing an existing one.
    public int? Id { get; set; }

    [Display(Name = "Title")]
    [Required(ErrorMessage = "The title is required.")]
    [StringLength(Game.TitleMaxLength, ErrorMessage = "The title cannot exceed {1} characters.")]
    public string Title { get; set; } = string.Empty;

    // The year range is checked by the browser (min/max on the date input) and by GameService.
    // [Range] is not used here because jQuery Validation compares ranges as numbers, not dates.
    [Display(Name = "Release date")]
    public DateOnly? ReleaseDate { get; set; }

    [Display(Name = "Cover URL")]
    [Url(ErrorMessage = "The cover URL must be a valid http or https address.")]
    [StringLength(Game.CoverUrlMaxLength, ErrorMessage = "The cover URL cannot exceed {1} characters.")]
    public string? CoverUrl { get; set; }

    [Display(Name = "Summary")]
    public string? Summary { get; set; }

    // int? so an empty selection reaches [Required] and shows our message,
    // instead of the generic "The value '' is invalid." from a failed int conversion.
    [Display(Name = "Platform")]
    [Required(ErrorMessage = "Select a platform.")]
    public int? PlatformId { get; set; }

    // Options for the platform drop-down. Filled by the controller, never posted by the form:
    // [BindNever] ignores it on POST and [ValidateNever] skips it during validation.
    [BindNever]
    [ValidateNever]
    public IEnumerable<SelectListItem> PlatformOptions { get; set; } = [];

    // Only called after ModelState.IsValid, so PlatformId always has a value here.
    public GameInputDto ToInputDto() =>
        new(
            Title,
            ReleaseDate,
            CoverUrl,
            Summary,
            PlatformId ?? 0);

    public static GameFormViewModel FromDto(GameDto dto) =>
        new()
        {
            Id = dto.Id,
            Title = dto.Title,
            ReleaseDate = dto.ReleaseDate,
            CoverUrl = dto.CoverUrl,
            Summary = dto.Summary,
            PlatformId = dto.PlatformId
        };
}
