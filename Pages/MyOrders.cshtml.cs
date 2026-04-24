using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestautAppFinal.Pages
{
    [Authorize]
    public class MyOrdersModel : PageModel
    {
        private readonly IOrderService _orderService;

        public MyOrdersModel(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public List<OrderDto> Orders { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var userId))
                return Unauthorized();

            Orders = await _orderService.GetMyOrdersAsync(userId);
            return Page();
        }
    }
}
