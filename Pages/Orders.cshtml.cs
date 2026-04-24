using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestautAppFinal.Pages
{
    [Authorize]
    public class OrdersModel : PageModel
    {
        private readonly IOrderService _orderService;
        private readonly IDishService _dishService;
        private readonly ITableService _tableService;

        public OrdersModel(IOrderService orderService, IDishService dishService, ITableService tableService)
        {
            _orderService = orderService;
            _dishService = dishService;
            _tableService = tableService;
        }

        [BindProperty]
        public OrderDto OrderRequest { get; set; } = new();

        public List<DishDto> AvailableDishes { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAvailableDishesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadAvailableDishesAsync();
                return Page();
            }

            int userId;
            try
            {
                userId = GetCurrentUserId();
            }
            catch
            {
                return Unauthorized();
            }

            OrderRequest.UserId = userId;
            OrderRequest.Date = DateTime.Now;

            int? reservedTableNum = null;

            try
            {
                // ✅ Si ce n'est PAS à emporter -> réserver automatiquement une table
                if (!OrderRequest.IsTakeaway)
                {
                    var reserved = await _tableService.ReserveFirstAvailableTableAsync(userId);
                    if (reserved == null)
                    {
                        TempData["ErrorMessage"] = "Aucune table disponible pour le moment. Veuillez réessayer.";
                        await LoadAvailableDishesAsync();
                        return Page();
                    }

                    reservedTableNum = reserved.TableNum;
                }

                // ✅ Créer la commande
                await _orderService.CreateOrderAsync(OrderRequest);

                // ✅ Message de succès + numéro de table si sur place
                TempData["SuccessMessage"] =
                    reservedTableNum.HasValue
                        ? $"Commande passée avec succès ! Table réservée : N° {reservedTableNum.Value}"
                        : "Commande passée avec succès !";

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                // ⚠️ Si on avait réservé une table mais la commande échoue, on libère la table
                if (reservedTableNum.HasValue)
                {
                    try { await _tableService.ReleaseTableAsync(reservedTableNum.Value, userId); }
                    catch { /* on ignore pour ne pas masquer l'erreur principale */ }
                }

                TempData["ErrorMessage"] = $"Erreur lors de la commande : {ex.Message}";
                await LoadAvailableDishesAsync();
                return Page();
            }
        }

        private async Task LoadAvailableDishesAsync()
        {
            AvailableDishes = (await _dishService.GetAllDishesAsync()).ToList();
        }

        private int GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var id))
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");

            return id;
        }
    }
}
