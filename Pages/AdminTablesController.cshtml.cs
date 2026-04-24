using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminTablesController : PageModel
    {
        private readonly ITableService _tableService;
        private readonly IUserService _userService;

        public IList<TableDto> Tables { get; set; } = new List<TableDto>();
        [BindProperty]
        public TableDto NewTable { get; set; } = new();

        public string ErrorMessage { get; set; } = "";

        public AdminTablesController(ITableService tableService, IUserService userService)
        {
            _tableService = tableService;
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsUserAdminAsync())
            {
                return Forbid();
            }

            Tables = (IList<TableDto>)await _tableService.GetAllTablesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!await IsUserAdminAsync())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                Tables = (IList<TableDto>)await _tableService.GetAllTablesAsync();
                return Page();
            }

            try
            {
                await _tableService.CreateTableAsync(NewTable);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
                Tables = (IList<TableDto>)await _tableService.GetAllTablesAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostSetAvailabilityAsync(int tableNum, bool isAvailable)
        {
            if (!await IsUserAdminAsync())
            {
                return Forbid();
            }

            await _tableService.UpdateTableAvailabilityAsync(tableNum, isAvailable);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int tableNum)
        {
            if (!await IsUserAdminAsync())
            {
                return Forbid();
            }

            var result = await _tableService.DeleteTableAsync(tableNum);
            if (!result)
            {
                ErrorMessage = "Échec de la suppression.";
            }

            return RedirectToPage();
        }

        private async Task<bool> IsUserAdminAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var id))
                return false;

            return await _userService.IsUserAdminAsync(id);
        }
    }
}