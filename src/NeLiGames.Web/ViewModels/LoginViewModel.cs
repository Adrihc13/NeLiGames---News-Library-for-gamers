using System.ComponentModel.DataAnnotations;

namespace NeLiGames.Web.ViewModels;

public class LoginViewModel
{
    // Contains '@' → treated as an email; otherwise → treated as a user name.
    [Display(Name = "Email or user name")]
    [Required(ErrorMessage = "Enter your email or user name.")]
    public string EmailOrUserName { get; set; } = string.Empty;

    [Display(Name = "Password")]
    [Required(ErrorMessage = "The password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    // true → persistent cookie (survives closing the browser); false → session cookie.
    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    // Page the user wanted to open before being sent to the login (optional).
    public string? ReturnUrl { get; set; }
}
