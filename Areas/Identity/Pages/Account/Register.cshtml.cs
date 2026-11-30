using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectoryAsync.Models;
using MovieDirectoryAsync.Security;

namespace MovieDirectoryAsync.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser>
        _userManager;

    private readonly SignInManager<ApplicationUser>
        _signInManager;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string ReturnUrl { get; set; } = "/";

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(128, MinimumLength = 12)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(Password),
            ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = GetLocalReturnUrl(returnUrl);
    }

    public async Task<IActionResult> OnPostAsync(
        string? returnUrl = null)
    {
        ReturnUrl = GetLocalReturnUrl(returnUrl);

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new ApplicationUser
        {
            FullName = Input.FullName.Trim(),

            Email = Input.Email.Trim(),

            UserName = Input.Email.Trim(),

            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(
            user, Input.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return Page();
        }

        var roleResult = await _userManager
            .AddToRoleAsync(user, AppRoles.Member);

        if (!roleResult.Succeeded)
        {
            // Attempt to undo incomplete registration
            var cleanupResult =
                await _userManager.DeleteAsync(user);

            if (!cleanupResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Unable to clean up registration.");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to complete registration.");

            return Page();
        }

        // Development configuration only:
        // confirmed accounts are not yet required.
        await _signInManager.SignInAsync(
            user, isPersistent: false);

        return LocalRedirect(ReturnUrl);
    }

    private string GetLocalReturnUrl(string? returnUrl)
    {
        return Url.IsLocalUrl(returnUrl)
            ? returnUrl!
            : Url.Content("~/");
    }
}