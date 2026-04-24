using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs.Auth;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterRequest RegisterInput { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userDto = await _authService.RegisterAsync(
                RegisterInput.Username,
                RegisterInput.Email,
                RegisterInput.Password,
                RegisterInput.PhoneNum
            );

            if (userDto == null)
            {
                ModelState.AddModelError(string.Empty, "Cet email est déjà utilisé.");
                return Page();
            }

            TempData["SuccessMessage"] = "Votre compte a été créé avec succès.";
            return RedirectToPage("./Login");
        }
    }
}