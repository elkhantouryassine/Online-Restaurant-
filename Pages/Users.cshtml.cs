using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly IUserService _userService;

        public UsersModel(IUserService userService)
        {
            _userService = userService;
        }

        public List<UserDto> Users { get; set; } = new();

        [BindProperty]
        public UserDto NewUser { get; set; } = new();

        // ✅ clé courante pour update
        [BindProperty]
        public int CurrentId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsUserAdminDbAsync()) return Forbid();

            Users = (await _userService.GetAllUsersAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!await IsUserAdminDbAsync()) return Forbid();

            if (!ModelState.IsValid)
            {
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }

            try
            {
                await _userService.CreateUserAsync(NewUser);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!await IsUserAdminDbAsync()) return Forbid();

            if (CurrentId <= 0)
            {
                ModelState.AddModelError("", "Id utilisateur invalide.");
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(NewUser.Password))
            {
                ModelState.Remove("NewUser.Password");
            }

            if (!ModelState.IsValid)
            {
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }

            try
            {
                var updatedUser = await _userService.UpdateUserAsync(CurrentId, NewUser);
                if (updatedUser == null)
                {
                    ModelState.AddModelError("", "Utilisateur introuvable.");
                    Users = (await _userService.GetAllUsersAsync()).ToList();
                    return Page();
                }

                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            if (!await IsUserAdminDbAsync()) return Forbid();

            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                TempData["ErrorMessage"] = "Échec de la suppression de l'utilisateur.";
            }

            return RedirectToPage();
        }

        // ✅ Vérif Admin via DB (comme ton IsUserManagerAsync)
        private async Task<bool> IsUserAdminDbAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return false;

            var user = await _userService.GetUserByIdAsync(userId);
            return user?.Role == "Admin";
        }
    }
}
