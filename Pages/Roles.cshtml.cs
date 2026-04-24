using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Admin")]
    public class RolesModel : PageModel
    {
        private readonly IRoleService _roleService;

        public RolesModel(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public List<RoleDto> Roles { get; private set; } = new();

        [BindProperty]
        public RoleDto NewRole { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Roles = (await _roleService.GetAllRolesAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                Roles = (await _roleService.GetAllRolesAsync()).ToList();
                return Page();
            }

            try
            {
                await _roleService.CreateRoleAsync(NewRole);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Roles = (await _roleService.GetAllRolesAsync()).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync(string currentName)
        {
            if (!ModelState.IsValid)
            {
                Roles = (await _roleService.GetAllRolesAsync()).ToList();
                return Page();
            }

            try
            {
                var updatedRole = await _roleService.UpdateRoleAsync(currentName, NewRole);
                if (updatedRole == null)
                    ModelState.AddModelError("", "Rôle introuvable.");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            Roles = (await _roleService.GetAllRolesAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string name)
        {
            try
            {
                var result = await _roleService.DeleteRoleAsync(name);
                if (!result)
                    ModelState.AddModelError("", "Échec de la suppression du rôle.");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return RedirectToPage();
        }
    }
}
