using CleanArch.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CleanArch.MVC.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole(AppRoles.Admin))
            {
                return RedirectToAction("Create", "Users", new { area = "" });
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            return Forbid();
        }
    }
}
