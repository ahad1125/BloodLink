using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BloodLink.Areas.Identity.Pages.Account;

public sealed class RegisterModel : PageModel
{
    public IActionResult OnGet() => RedirectToAction("Register", "Home");

    public IActionResult OnPost() => RedirectToAction("Register", "Home");
}
