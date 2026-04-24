using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestautAppFinal.Pages
{
    public class TablesClientActionsModel : PageModel
    {
        private readonly ITableService _tableService;

        public TablesClientActionsModel(ITableService tableService)
        {
            _tableService = tableService;
        }

        public async Task<IActionResult> OnPostReserveAsync(int tableNum, string? returnUrl)
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                var ru = string.IsNullOrWhiteSpace(returnUrl) ? Url.Page("/Index") : returnUrl;
                return RedirectToPage("/Identity/Account/Register", new { returnUrl = ru });
            }

            var userId = GetUserId();

            var reserved = await _tableService.ReserveTableAsync(tableNum, userId);
            TempData["Toast"] = reserved == null
                ? "❌ Table indisponible."
                : $"✅ Table réservée : N° {tableNum}";

            return RedirectBack(returnUrl);
        }

        public async Task<IActionResult> OnPostReleaseAsync(int tableNum, string? returnUrl)
        {
            if (User?.Identity?.IsAuthenticated != true)
                return RedirectBack(returnUrl);

            var userId = GetUserId();

            var released = await _tableService.ReleaseTableAsync(tableNum, userId);
            TempData["Toast"] = released == null
                ? "❌ Vous ne pouvez pas libérer cette table."
                : $"✅ Table libérée : N° {tableNum}";

            return RedirectBack(returnUrl);
        }

        private int GetUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var id))
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            return id;
        }

        private IActionResult RedirectBack(string? returnUrl)
        {
            var url = (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                ? returnUrl
                : Url.Page("/Index")!;

            // ✅ on ajoute un flag pour rouvrir le modal après redirect
            url = url.Contains("?") ? $"{url}&openTablesModal=1" : $"{url}?openTablesModal=1";
            return Redirect(url);
        }
    }
}
