using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DishesController : ControllerBase
    {
        private readonly IDishService _dishService;
        private readonly IUserService _userService;

        public DishesController(IDishService dishService, IUserService userService)
        {
            _dishService = dishService;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DishDto>>> GetAll()
        {
            var Dishs = await _dishService.GetAllDishesAsync();
            return Ok(Dishs);
        }
        
        [HttpGet("{name}")]
        public async Task<ActionResult<DishDto>> Get(string name)
        {
            var dish = await _dishService.GetDishAsync(name);
            return dish == null ? NotFound() : Ok(dish);
        }

        [HttpPost]
        public async Task<ActionResult<DishDto>> Create(DishDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var dish = await _dishService.CreateDishAsync(dto);
                return CreatedAtAction(nameof(Get), new { name = dish.Name }, dish);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{currentName}")]
        public async Task<ActionResult<DishDto>> Update(string currentName, DishDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var dish = await _dishService.UpdateDishAsync(currentName, dto);
                return dish == null ? NotFound() : Ok(dish);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{name}")]
        public async Task<IActionResult> Delete(string name)
        {
            await EnsureManagerAsync();
            var result = await _dishService.DeleteDishAsync(name);
            return result ? NoContent() : NotFound();
        }
    }
}
