using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IOrderService
    {
        Task CreateOrderAsync(OrderDto orderRequest);
        Task<OrderDto> PlaceOrderAsync(int userId, string dishName, bool isTakeaway = false);
        Task<List<OrderDto>> GetMyOrdersAsync(int userId);
        Task<OrderDto?> GetMyOrderByIdAsync(int orderId, int userId);
    }
}
