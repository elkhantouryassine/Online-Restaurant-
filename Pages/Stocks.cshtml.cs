using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Manager")]
    public class StocksModel : PageModel
    {
        private readonly IStockService _stockService;
        private readonly IUserService _userService;

        public StocksModel(IStockService stockService, IUserService userService)
        {
            _stockService = stockService;
            _userService = userService;
        }

        public List<StockDto> Stocks { get; set; } = new();
        [BindProperty]
        public StockDto NewStock { get; set; } = new();

        // ✅ Supprimé : inutile avec name="currentProduct"
        // public string CurrentProduct { get; set; } = "";

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();
            Stocks = (List<StockDto>)await _stockService.GetAllStocksAsync();
            return Page();
        }

        public async Task<ActionResult> OnPostCreateAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            if (ImageFile?.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);
                NewStock.Image = ms.ToArray();
            }

            if (!ModelState.IsValid)
            {
                Stocks = (List<StockDto>)await _stockService.GetAllStocksAsync();
                return Page();
            }

            try
            {
                await _stockService.CreateStockAsync(NewStock);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Stocks = (List<StockDto>)await _stockService.GetAllStocksAsync();
                return Page();
            }

            return RedirectToPage();
        }

        public async Task<ActionResult> OnPostUpdateAsync(string currentProduct)
        {
            if (!await IsUserManagerAsync()) return Forbid();

            if (ImageFile == null || ImageFile.Length == 0)
            {
                var existing = await _stockService.GetStockAsync(currentProduct);
                NewStock.Image = existing?.Image;
            }
            else
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);
                NewStock.Image = ms.ToArray();
            }

            if (!ModelState.IsValid)
            {
                Stocks = (List<StockDto>)await _stockService.GetAllStocksAsync();
                return Page();
            }

            try
            {
                var updated = await _stockService.UpdateStockAsync(currentProduct, NewStock);
                if (updated == null)
                    ModelState.AddModelError("", "Stock introuvable.");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            Stocks = (List<StockDto>)await _stockService.GetAllStocksAsync();
            return Page();
        }

        public async Task<ActionResult> OnPostDeleteAsync(string product)
        {
            if (!await IsUserManagerAsync()) return Forbid();

            try
            {
                var result = await _stockService.DeleteStockAsync(product);
                if (!result)
                    ModelState.AddModelError("", "Échec de la suppression.");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return RedirectToPage();
        }

        private async Task<bool> IsUserManagerAsync()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var id)) return false;
            var user = await _userService.GetUserByIdAsync(id);
            return user?.Role == "Manager";
        }
    }
}