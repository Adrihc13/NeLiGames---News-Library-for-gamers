using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NeLiGames.Domain.Common;
using NeLiGames.Infrastructure.Identity;
using NeLiGames.Web.ViewModels;

namespace NeLiGames.Web.Controllers;

// UserManager and SignInManager already are the "services" for accounts (provided by Identity),
// so this controller uses them directly instead of wrapping them in an Application service.
public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILogger<AccountController> logger) : Controller
{
    // GET: /Account/Register
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    // POST: /Account/Register
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.UserName.Trim(),
            Email = model.Email.Trim()
        };

        // Hashes the password and validates it (password rules, unique user name and email).
        var createResult = await userManager.CreateAsync(user, model.Password);

        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.User);

        if (!roleResult.Succeeded)
        {
            logger.LogError("Could not add user {UserName} to the {Role} role.", user.UserName, Roles.User);
        }

        // Signs the new user in straight away (creates the authentication cookie).
        await signInManager.SignInAsync(user, isPersistent: false);

        logger.LogInformation("User {UserName} registered.", user.UserName);

        TempData["SuccessMessage"] = $"Welcome to NeLiGames, {user.UserName}!";
        return RedirectToLocal(model.ReturnUrl);
    }

    // GET: /Account/Login
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST: /Account/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await FindByEmailOrUserNameAsync(model.EmailOrUserName);

        if (user is not null)
        {
            // lockoutOnFailure: counts failed attempts and locks the account after 5 (see AddIdentityServices).
            var result = await signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                logger.LogInformation("User {UserName} logged in.", user.UserName);
                return RedirectToLocal(model.ReturnUrl);
            }

            if (result.IsLockedOut)
            {
                logger.LogWarning("User {UserName} is locked out.", user.UserName);
                ModelState.AddModelError(
                    string.Empty,
                    "This account is locked after too many failed attempts. Try again in a few minutes.");
                return View(model);
            }
        }

        // Same message whether the account exists or not, so the login does not reveal
        // which emails or user names are registered.
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(model);
    }

    // POST: /Account/Logout
    // A POST with anti-forgery token: a GET link could be triggered by another site (CSRF).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        TempData["SuccessMessage"] = "You have been logged out.";
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    // GET: /Account/AccessDenied
    // Identity redirects here when a logged-in user lacks the required policy or role
    // (anonymous users are sent to the login page instead).
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // User names cannot contain '@', so the value is unambiguous.
    // Both lookups are case-insensitive (Identity compares normalized values).
    private async Task<ApplicationUser?> FindByEmailOrUserNameAsync(string emailOrUserName)
    {
        var value = emailOrUserName.Trim();

        return value.Contains('@')
            ? await userManager.FindByEmailAsync(value)
            : await userManager.FindByNameAsync(value);
    }

    // Only redirects to pages of this site. Redirecting to any returnUrl would be an
    // "open redirect": a link like /Account/Login?returnUrl=https://evil.example could
    // send users to a fake site right after a real login.
    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
