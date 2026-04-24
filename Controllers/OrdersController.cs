using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Controllers
{
    public class PlaceOrderRequest
    {
        public int UserId { get; set; }
        public string DishName { get; set; } = null!;
        public bool IsTakeaway { get; set; } = false;
    }
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService; // ✅ Utilisé à la place de IRolePermissionService

        public OrdersController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        [HttpPost("place")]
        public async Task<ActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized();

            if (request.UserId != currentUserId)
                return Forbid("Vous ne pouvez passer une commande que pour vous-même.");


            var userDto = await _userService.GetUserByIdAsync(currentUserId);
            if (userDto == null)
                return NotFound("Utilisateur non trouvé.");

            if (userDto.Role != "Client")
                return Forbid("Seuls les clients peuvent passer des commandes.");

            try
            {
                var orderDto = await _orderService.PlaceOrderAsync(request.UserId, request.DishName, request.IsTakeaway);
                return Ok(orderDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
