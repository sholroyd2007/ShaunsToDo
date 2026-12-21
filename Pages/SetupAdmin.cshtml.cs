using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShaunsToDo.Data;
using ShaunsToDo.Services;

namespace ShaunsToDo.Pages;

[AllowAnonymous]
public class SetupAdminModel(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    AdminSetupService adminSetupService) : PageModel
{
    public string AdminEmail => DbInitializer.AdminEmail;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Admin Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await adminSetupService.IsAdminSetupRequiredAsync(userManager))
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await adminSetupService.IsAdminSetupRequiredAsync(userManager))
        {
            return RedirectToPage("/Index");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var adminUser = await userManager.FindByEmailAsync(DbInitializer.AdminEmail);
        if (adminUser is null)
        {
            ModelState.AddModelError(string.Empty, "Admin user record was not found.");
            return Page();
        }

        if (await userManager.HasPasswordAsync(adminUser))
        {
            adminSetupService.MarkComplete();
            return RedirectToPage("/Index");
        }

        var result = await userManager.AddPasswordAsync(adminUser, Input.Password);
        if (result.Succeeded)
        {
            adminSetupService.MarkComplete();
            await signInManager.SignInAsync(adminUser, isPersistent: false);
            TempData["StatusMessage"] = $"Welcome! Password configured for {DbInitializer.AdminEmail}.";
            return RedirectToPage("/Index");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}
