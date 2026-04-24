using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class OrderService : IOrderService
    {
        private readonly RestautDb2Context _context;
        private readonly IStockService _stockService;

        public OrderService(RestautDb2Context context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        private static OrderDto ToDto(Order o) => new()
        {
            Id = o.Id,
            Date = o.Date,
            IsTakeaway = o.Istakeaway,
            Price = o.Price,
            UserId = o.UserId,
            UserName = o.User?.Username ?? "Inconnu",
            DishName = o.DishName
        };

        public async Task<List<OrderDto>> GetMyOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.Date)
                .ToListAsync();

            return orders.Select(ToDto).ToList();
        }

        public async Task<OrderDto?> GetMyOrderByIdAsync(int orderId, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            return order == null ? null : ToDto(order);
        }

        public System.Threading.Tasks.Task CreateOrderAsync(OrderDto orderRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<OrderDto> PlaceOrderAsync(int userId, string dishName, bool isTakeaway = false)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Utilisateur non trouvé.");
            if (user.Role != "client")
                throw new UnauthorizedAccessException("Seuls les clients peuvent passer des commandes.");

            var dish = await _context.Dishes.FindAsync(dishName);
            if (dish == null)
                throw new InvalidOperationException("Le plat spécifié n'existe pas.");

            var ingredients = await _context.DishProducts
                .Where(dp => dp.DishName == dishName)
                .ToListAsync();

            if (!ingredients.Any())
                throw new InvalidOperationException("Ce plat n'a pas d'ingrédients définis.");

            foreach (var ing in ingredients)
            {
                if (!await _stockService.IsStockSufficientAsync(ing.StockProduct, ing.QuantityUsed))
                {
                    throw new InvalidOperationException(
                        $"Stock insuffisant pour l'ingrédient '{ing.StockProduct}'. " +
                        $"Requis : {ing.QuantityUsed}");
                }
            }

            var order = new Order
            {
                Date = DateTime.Now,
                DishName = dishName,
                UserId = userId,
                Istakeaway = isTakeaway,
                Price = dish.Price // On utilise le prix actuel du plat
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Enregistrer la commande d'abord

            // 6. Décrémenter le stock de chaque ingrédient
            foreach (var ing in ingredients)
            {
                var stock = await _context.Stocks.FindAsync(ing.StockProduct);
                if (stock != null)
                {
                    stock.Quantity -= ing.QuantityUsed;
                    // Optionnel : empêcher le stock négatif (déjà garanti par IsStockSufficientAsync)
                }
            }

            await _context.SaveChangesAsync();

            return ToDto(order);
        }
    }
}
