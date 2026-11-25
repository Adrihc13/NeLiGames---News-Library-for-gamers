using Microsoft.AspNetCore.Mvc.Rendering;
using NeLiGames.Application.DTOs;

namespace NeLiGames.Web.ViewModels;

// Data for the games list: the games plus the state of the platform filter.
public class GameListViewModel
{
    public required IReadOnlyList<GameDto> Games { get; init; }

    // Selected platform in the filter (null = all platforms).
    public int? PlatformId { get; init; }

    public required IEnumerable<SelectListItem> PlatformOptions { get; init; }
}
