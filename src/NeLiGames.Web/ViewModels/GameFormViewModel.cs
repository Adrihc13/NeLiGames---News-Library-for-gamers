using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeLiGames.Application.DTOs;

namespace NeLiGames.Web.ViewModels;

// Form model shared by the Create and Edit views.
public class GameFormViewModel
{
    // null when creating a new game, set when editing an existing one.
    public int? Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateOnly? ReleaseDate { get; set; }

    public string? CoverUrl { get; set; }

    public string? Summary { get; set; }

    public int PlatformId { get; set; }

    // Options for the platform drop-down. Filled by the controller, never posted by the form:
    // [BindNever] ignores it on POST and [ValidateNever] skips it during validation.
    [BindNever]
    [ValidateNever]
    public IEnumerable<SelectListItem> PlatformOptions { get; set; } = [];

    public GameInputDto ToInputDto() =>
        new(
            Title,
            ReleaseDate,
            CoverUrl,
            Summary,
            PlatformId);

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
