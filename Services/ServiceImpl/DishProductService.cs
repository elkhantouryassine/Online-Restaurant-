using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class DishProductService : IDishProductService
    {
        private readonly RestautDb2Context _context;
        private readonly IStockService _stockService;

        public DishProductService(RestautDb2Context context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        public async Task<IEnumerable<DishProductDto>> GetIngredientsForDishAsync(string dishName)
        {
            var ingredients = await _context.DishProducts
                .Where(dp => dp.DishName == dishName)
                .ToListAsync();
            return ingredients.Select(dp => dp.ToDto());
        }

        public async Task<DishProductDto> AddIngredientToDishAsync(DishProductDto dto)
        {
            if (!await _context.Dishes.AnyAsync(d => d.Name == dto.DishName))
                throw new InvalidOperationException("Le plat spécifié n'existe pas.");

            if (!await _context.Stocks.AnyAsync(s => s.Product == dto.ProductName))
                throw new InvalidOperationException("Le produit n'existe pas en stock.");

            var dishProduct = new DishProduct
            {
                DishName = dto.DishName,
                StockProduct = dto.ProductName,
                QuantityUsed = dto.QuantityUsed
            };

            _context.DishProducts.Add(dishProduct);
            await _context.SaveChangesAsync();
            return dishProduct.ToDto();
        }

        public async Task<bool> RemoveIngredientFromDishAsync(string dishName, string productName)
        {
            var link = await _context.DishProducts
                .FirstOrDefaultAsync(dp => dp.DishName == dishName && dp.StockProduct == productName);
            if (link == null) return false;

            _context.DishProducts.Remove(link);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
