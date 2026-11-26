using System.ComponentModel.DataAnnotations;
using NeLiGames.Infrastructure.Identity;

namespace NeLiGames.Web.ViewModels;

public class RegisterViewModel
{
    // Public nickname shown on the site (reviews, rankings). The email is never shown.
    [Display(Name = "User name")]
    [Required(ErrorMessage = "The user name is required.")]
    [StringLength(
        ApplicationUser.UserNameMaxLength,
        MinimumLength = ApplicationUser.UserNameMinLength,
        ErrorMessage = "The user name must be between {2} and {1} characters.")]
    [RegularExpression(
        "^[a-zA-Z0-9._-]+$",
        ErrorMessage = "The user name can only contain letters, numbers, dots, hyphens and underscores.")]
    public string UserName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "The email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256, ErrorMessage = "The email cannot exceed {1} characters.")]
    public string Email { get; set; } = string.Empty;

    // The full password rules (upper case, lower case, digit) are checked by Identity;
    // its error messages are shown in the validation summary.
    [Display(Name = "Password")]
    [Required(ErrorMessage = "The password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "The password must be at least {2} characters long.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Confirm password")]
    [Required(ErrorMessage = "Confirm the password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    // Page the user wanted to open before being sent to register (optional).
    public string? ReturnUrl { get; set; }
}
