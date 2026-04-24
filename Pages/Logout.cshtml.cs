using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.Models;

namespace RestautAppFinal.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnPost(string? returnUrl = null)
        {
            // ✅ supprimer le cookie qui contient ton JWT
            Response.Cookies.Delete("AuthToken");

            // (optionnel) si tu as d'autres cookies
            Response.Cookies.Delete(".AspNetCore.Cookies");
            Response.Cookies.Delete(".AspNetCore.Identity.Application");

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToPage("/Login");
        }
    }
}
