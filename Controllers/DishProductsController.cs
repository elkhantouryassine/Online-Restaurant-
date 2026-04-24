using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DishProductsController : ControllerBase
    {
        private readonly IDishProductService _dishProductService;
        private readonly IUserService _userService;

        public DishProductsController(IDishProductService dishProductService, IUserService userService)
        {
            _dishProductService = dishProductService;
            _userService = userService;
        }
        private async Task EnsureManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException();

            var user = await _userService.GetUserByIdAsync(userId);
            if (user?.Role != "Manager")
                throw new UnauthorizedAccessException("Accès réservé au Manager.");
        }

        [HttpGet("{dishName}/ingredients")]
        public async Task<ActionResult<IEnumerable<DishProductDto>>> GetIngredients(string dishName)
        {
            await EnsureManagerAsync();
            var ingredients = await _dishProductService.GetIngredientsForDishAsync(dishName);
            return Ok(ingredients);
        }

        
        [HttpPost("{dishName}/ingredients")]
        public async Task<ActionResult<DishProductDto>> AddIngredient(string dishName, DishProductDto dto)
        {
            await EnsureManagerAsync();
            dto.DishName = dishName;
            try
            {
                var result = await _dishProductService.AddIngredientToDishAsync(dto);
                return CreatedAtAction(nameof(GetIngredients), new { dishName }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{dishName}/ingredients/{productName}")]
        public async Task<IActionResult> RemoveIngredient(string dishName, string productName)
        {
            await EnsureManagerAsync();
            var result = await _dishProductService.RemoveIngredientFromDishAsync(dishName, productName);
            return result ? NoContent() : NotFound();
        }

    }
}
