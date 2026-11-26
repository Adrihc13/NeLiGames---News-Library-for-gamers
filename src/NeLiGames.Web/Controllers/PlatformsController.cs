using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeLiGames.Application.Errors;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Common;
using NeLiGames.Web.ViewModels;

namespace NeLiGames.Web.Controllers;

// Thin controller: it only translates HTTP <-> service calls.
// All business rules live in IPlatformService.
//
// Secure by default: every action requires CanManageCatalog unless marked [AllowAnonymous],
// so a new action added later is protected even if nobody remembers to mark it.
[Authorize(Policy = Policies.CanManageCatalog)]
public class PlatformsController(IPlatformService platformService) : Controller
{
    // GET: /Platforms
    [AllowAnonymous]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var platforms = await platformService.GetAllAsync(cancellationToken);

        return View(platforms);
    }

    // GET: /Platforms/Details/{id}
    [AllowAnonymous]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var platform = await platformService.GetByIdAsync(id, cancellationToken);

        return platform is null ? NotFound() : View(platform);
    }

    // GET: /Platforms/Create
    public IActionResult Create()
    {
        return View(new PlatformFormViewModel());
    }

    // POST: /Platforms/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        PlatformFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await platformService.CreateAsync(model.ToInputDto(), cancellationToken);

        if (!result.IsSuccess)
        {
            // Show the business error and redisplay the form with the user's input.
            ModelState.AddModelError(string.Empty, result.Error.Message);
            return View(model);
        }

        // Post/Redirect/Get: TempData survives the redirect to the next request.
        TempData["SuccessMessage"] = $"Platform '{model.Name.Trim()}' created.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Platforms/Edit/{id}
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var platform = await platformService.GetByIdAsync(id, cancellationToken);

        return platform is null ? NotFound() : View(PlatformFormViewModel.FromDto(platform));
    }

    // POST: /Platforms/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        PlatformFormViewModel model,
        CancellationToken cancellationToken)
    {
        // The id in the URL and the id in the form must match.
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await platformService.UpdateAsync(id, model.ToInputDto(), cancellationToken);

        if (!result.IsSuccess)
        {
            // Records compare by value, so the error can be compared with the catalog entry.
            if (result.Error == PlatformErrors.NotFound(id))
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, result.Error.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Platform '{model.Name.Trim()}' updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Platforms/Delete/{id} (confirmation page)
    // Policies add up: the class policy (CanManageCatalog) AND this one must both pass.
    [Authorize(Policy = Policies.CanDeleteCatalog)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var platform = await platformService.GetByIdAsync(id, cancellationToken);

        return platform is null ? NotFound() : View(platform);
    }

    // POST: /Platforms/Delete/{id}
    // C# does not allow two methods with the same signature (int id), so the method
    // has a different name and [ActionName] maps it to the same "Delete" URL.
    [HttpPost]
    [ActionName(nameof(Delete))]
    [Authorize(Policy = Policies.CanDeleteCatalog)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await platformService.DeleteAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.Error == PlatformErrors.NotFound(id))
            {
                return NotFound();
            }

            TempData["ErrorMessage"] = result.Error.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Platform deleted.";
        return RedirectToAction(nameof(Index));
    }
}
