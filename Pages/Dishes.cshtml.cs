using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Manager")]
    public class DishesModel : PageModel
    {
        private readonly IDishService _dishService;
        private readonly IUserService _userService;
        private readonly IStockService _stockService;

        public DishesModel(IDishService dishService, IUserService userService, IStockService stockService)
        {
            _dishService = dishService;
            _userService = userService;
            _stockService = stockService;
        }

        public List<DishDto> Dishes { get; set; } = new();
        public List<string> AllProducts { get; set; } = new();

        [BindProperty]
        public DishDto NewDish { get; set; } = new();

        [BindProperty]
        [ValidateNever]

        public string CurrentName { get; set; } = "";

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        [BindProperty]
        public List<string> IngredientNames { get; set; } = new();

        [BindProperty]
        public List<decimal> IngredientQuantities { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            Dishes = (await _dishService.GetAllDishesAsync()).ToList();
            AllProducts = await _stockService.GetAllProductNamesAsync();

            NewDish = new DishDto();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            AllProducts = await _stockService.GetAllProductNamesAsync();

            NewDish.Name = NewDish.Name?.Trim();
            if (string.IsNullOrWhiteSpace(NewDish.Name))
                ModelState.AddModelError("NewDish.Name", "Le nom du plat est obligatoire.");

            if (ImageFile != null && ImageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);
                NewDish.Image = ms.ToArray();
            }

            var ingredients = new List<DishProductDto>();
            for (int i = 0; i < IngredientNames.Count && i < IngredientQuantities.Count; i++)
            {
                var pname = IngredientNames[i]?.Trim();
                var qty = IngredientQuantities[i];

                if (!string.IsNullOrWhiteSpace(pname) && qty > 0 && AllProducts.Contains(pname))
                {
                    ingredients.Add(new DishProductDto
                    {
                        ProductName = pname,
                        QuantityUsed = (int)qty
                    });
                }
            }
            NewDish.Ingredients = ingredients;
            ModelState.Remove("CurrentName");

            if (!ModelState.IsValid)
            {
                Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                return Page();
            }

            try
            {
                await _dishService.CreateDishAsync(NewDish);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            AllProducts = await _stockService.GetAllProductNamesAsync();

            if (string.IsNullOrWhiteSpace(CurrentName))
            {
                ModelState.AddModelError("", "Nom du plat invalide pour la mise à jour.");
                Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                return Page();
            }

            // ✅ on ne renomme pas la PK
            NewDish.Name = CurrentName;

            // Image optionnelle
            if (ImageFile != null && ImageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);
                NewDish.Image = ms.ToArray();
            }
            else
            {
                // null => service garde l'ancienne
                NewDish.Image = null;
            }

            // Mapper ingrédients (IMPORTANT)
            var ingredients = new List<DishProductDto>();
            for (int i = 0; i < IngredientNames.Count && i < IngredientQuantities.Count; i++)
            {
                var pname = IngredientNames[i]?.Trim();
                var qty = IngredientQuantities[i];

                if (!string.IsNullOrWhiteSpace(pname) && qty > 0 && AllProducts.Contains(pname))
                {
                    ingredients.Add(new DishProductDto
                    {
                        ProductName = pname,
                        QuantityUsed = (int)qty
                    });
                }
            }
            NewDish.Ingredients = ingredients;

            if (!ModelState.IsValid)
            {
                Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                return Page();
            }

            try
            {
                var updated = await _dishService.UpdateDishAsync(CurrentName, NewDish);
                if (updated == null)
                {
                    ModelState.AddModelError("", "Plat introuvable.");
                    Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                    return Page();
                }
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                Dishes = (await _dishService.GetAllDishesAsync()).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(string name)
        {
            if (!await IsUserManagerAsync()) return Forbid();

            await _dishService.DeleteDishAsync(name);
            return RedirectToPage();
        }

        private async Task<bool> IsUserManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return false;

            var user = await _userService.GetUserByIdAsync(userId);
            return user?.Role == "Manager";
        }
    }
}
