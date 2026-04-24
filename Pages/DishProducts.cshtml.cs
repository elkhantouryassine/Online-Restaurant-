using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Manager")]
    public class DishIngredientsModel : PageModel
    {
        private readonly IDishProductService _dishProductService;
        private readonly IUserService _userService;
        private readonly IDishService _dishService;
        private readonly IProductService _productService;

        public DishIngredientsModel(
            IDishProductService dishProductService,
            IUserService userService,
            IDishService dishService,
            IProductService productService)
        {
            _dishProductService = dishProductService;
            _userService = userService;
            _dishService = dishService;
            _productService = productService;
        }

        [BindProperty]
        public DishProductDto NewDishProduct { get; set; } = new();

        [FromRoute]
        public string DishName { get; set; } = "";

        public List<DishProductDto> Ingredients { get; set; } = new();
        public List<ProductDto> AllProducts { get; set; } = new();

        public async Task<ActionResult> OnGetAsync(string dishName)
        {
            if (!await IsUserManagerAsync())
                return Forbid();

            DishName = dishName;

            Ingredients = (List<DishProductDto>)await _dishProductService.GetIngredientsForDishAsync(DishName);
            AllProducts = await _productService.GetAllProductsAsync();

            return Page();
        }

        public async Task<ActionResult> OnPostAddIngredientAsync(string dishName)
        {
            if (!await IsUserManagerAsync())
                return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadDataAsync(dishName);
                return Page();
            }

            NewDishProduct.DishName = dishName;

            try
            {
                await _dishProductService.AddIngredientToDishAsync(NewDishProduct);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadDataAsync(dishName);
                return Page();
            }

            return RedirectToPage(new { dishName });
        }

        public async Task<ActionResult> OnPostRemoveIngredientAsync(string dishName, string productName)
        {
            if (!await IsUserManagerAsync())
                return Forbid();

            var result = await _dishProductService.RemoveIngredientFromDishAsync(dishName, productName);
            if (!result)
                ModelState.AddModelError("", "Échec de la suppression de l'ingrédient.");

            return RedirectToPage(new { dishName });
        }

        private async Task<bool> IsUserManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return false;

            var user = await _userService.GetUserByIdAsync(userId);
            return user?.Role == "Manager";
        }

        private async Task LoadDataAsync(string dishName)
        {
            Ingredients = (List<DishProductDto>)await _dishProductService.GetIngredientsForDishAsync(dishName);
            AllProducts = await _productService.GetAllProductsAsync();
        }
    }

    public class ProductDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync();
    }
}
