using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeLiGames.Application.DTOs;
using NeLiGames.Application.Errors;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Common;
using NeLiGames.Web.ViewModels;

namespace NeLiGames.Web.Controllers;

// Secure by default: every action requires CanManageCatalog unless marked [AllowAnonymous].
[Authorize(Policy = Policies.CanManageCatalog)]
public class GamesController(
    IGameService gameService,
    IPlatformService platformService) : Controller
{
    // GET: /Games
    // GET: /Games?platformId={platformId}
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        int? platformId,
        CancellationToken cancellationToken)
    {
        var model = new GameListViewModel
        {
            Games = await gameService.GetAllAsync(platformId, cancellationToken),
            PlatformId = platformId,
            PlatformOptions = await GetPlatformOptionsAsync(cancellationToken)
        };

        return View(model);
    }

    // GET: /Games/Details/{id}
    [AllowAnonymous]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var game = await gameService.GetByIdAsync(id, cancellationToken);

        return game is null ? NotFound() : View(game);
    }

    // GET: /Games/Create
    // GET: /Games/Create?platformId={platformId} (platform preselected)
    public async Task<IActionResult> Create(
        int? platformId,
        CancellationToken cancellationToken)
    {
        var model = new GameFormViewModel
        {
            PlatformId = platformId,
            PlatformOptions = await GetPlatformOptionsAsync(cancellationToken)
        };

        return View(model);
    }

    // POST: /Games/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        GameFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await RedisplayFormAsync(model, cancellationToken);
        }

        var result = await gameService.CreateAsync(model.ToInputDto(), cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error.Message);
            return await RedisplayFormAsync(model, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Game '{model.Title.Trim()}' created.";
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    // GET: /Games/Edit/{id}
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var game = await gameService.GetByIdAsync(id, cancellationToken);

        if (game is null)
        {
            return NotFound();
        }

        var model = GameFormViewModel.FromDto(game);
        model.PlatformOptions = await GetPlatformOptionsAsync(cancellationToken);

        return View(model);
    }

    // POST: /Games/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        GameFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return await RedisplayFormAsync(model, cancellationToken);
        }

        var result = await gameService.UpdateAsync(id, model.ToInputDto(), cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.Error == GameErrors.NotFound(id))
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, result.Error.Message);
            return await RedisplayFormAsync(model, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Game '{model.Title.Trim()}' updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Games/Delete/{id} (confirmation page)
    [Authorize(Policy = Policies.CanDeleteCatalog)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var game = await gameService.GetByIdAsync(id, cancellationToken);

        return game is null ? NotFound() : View(game);
    }

    // POST: /Games/Delete/{id}
    [HttpPost]
    [ActionName(nameof(Delete))]
    [Authorize(Policy = Policies.CanDeleteCatalog)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await gameService.DeleteAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Game deleted.";
        return RedirectToAction(nameof(Index));
    }

    // The drop-down options are not posted back with the form,
    // so they must be loaded again every time the form is shown.
    private async Task<IActionResult> RedisplayFormAsync(
        GameFormViewModel model,
        CancellationToken cancellationToken)
    {
        model.PlatformOptions = await GetPlatformOptionsAsync(cancellationToken);
        return View(model);
    }

    private async Task<IEnumerable<SelectListItem>> GetPlatformOptionsAsync(
        CancellationToken cancellationToken)
    {
        var platforms = await platformService.GetAllAsync(cancellationToken);

        return new SelectList(
            platforms,
            nameof(PlatformDto.Id),
            nameof(PlatformDto.Name));
    }
}
