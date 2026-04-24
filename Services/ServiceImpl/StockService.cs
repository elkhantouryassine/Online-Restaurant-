using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class StockService : IStockService
    {
        private readonly RestautDb2Context _context;

        public StockService(RestautDb2Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockDto>> GetAllStocksAsync()
            => (await _context.Stocks.ToListAsync()).Select(s => s.ToDto()).ToList();

        public async Task<StockDto?> GetStockAsync(string product)
        {
            var stock = await _context.Stocks.FindAsync(product);
            return stock?.ToDto();
        }

        public async Task<StockDto> CreateStockAsync(StockDto dto)
        {
            if (await _context.Stocks.AnyAsync(s => s.Product == dto.Product))
                throw new InvalidOperationException("Ce produit existe déjà en stock.");

            var stock = new Stock
            {
                Product = dto.Product,
                Description = dto.Description,
                Quantity = dto.Quantity,
                Image = dto.Image,
                Price = dto.Price,
            };

            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync();
            return stock.ToDto();
        }

        public async Task<StockDto?> UpdateStockAsync(string currentProduct, StockDto dto)
        {
            var existing = await _context.Stocks.FindAsync(currentProduct);
            if (existing == null) return null;

            if (dto.Product != currentProduct)
            {
                // Si le nom change, il faut gérer la clé primaire → délicat !
                // Soit interdire le changement de nom, soit supprimer + recréer
                throw new InvalidOperationException("Le nom du produit ne peut pas être modifié.");
            }

            existing.Description = dto.Description;
            existing.Quantity = dto.Quantity;
            existing.Price = dto.Price;
            existing.Image = dto.Image;

            await _context.SaveChangesAsync();
            return existing.ToDto();
        }

        public async Task<bool> DeleteStockAsync(string product)
        {
            var stock = await _context.Stocks.FindAsync(product);
            if (stock == null) return false;

            // Vérifier qu'aucun plat ne l'utilise
            if (await _context.DishProducts.AnyAsync(dp => dp.StockProduct == product))
                throw new InvalidOperationException("Ce produit est utilisé dans au moins un plat.");

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsStockSufficientAsync(string product, int requiredQuantity)
        {
            var stock = await _context.Stocks.FindAsync(product);
            return stock != null && stock.Quantity >= requiredQuantity;
        }

        public async Task<List<string>> GetAllProductNamesAsync()
        {
            return await _context.Stocks
                .Select(s => s.Product)
                .Distinct()
                .ToListAsync();
        }


    }
}
