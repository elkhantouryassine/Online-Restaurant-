using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestautAppFinal.Pages
{
    [Authorize]
    public class OrderDetailsModel : PageModel
    {
        private readonly IOrderService _orderService;
        private readonly IDishService _dishService;

        public OrderDetailsModel(IOrderService orderService, IDishService dishService)
        {
            _orderService = orderService;
            _dishService = dishService;
        }

        public OrderDto? Order { get; set; }
        public DishDto? Dish { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var userId))
                return Unauthorized();

            Order = await _orderService.GetMyOrderByIdAsync(id, userId);
            if (Order == null)
                return NotFound();

            Dish = await _dishService.GetDishAsync(Order.DishName);
            return Page();
        }

        public string? ToImageSrc(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            var base64 = Convert.ToBase64String(bytes);
            return $"data:image/*;base64,{base64}";
        }
    }
}
