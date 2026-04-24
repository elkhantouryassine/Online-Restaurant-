using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestautAppFinal.Pages
{
    [Authorize]
    public class MyTablesModel : PageModel
    {
        private readonly ITableService _tableService;

        public MyTablesModel(ITableService tableService)
        {
            _tableService = tableService;
        }

        public List<TableDto> MyTables { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var userId))
                return Unauthorized();

            MyTables = await _tableService.GetTablesForUserAsync(userId);
            return Page();
        }
    }
}
