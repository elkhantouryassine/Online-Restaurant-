using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class DishService : IDishService
    {
        private readonly RestautDb2Context _context;
        private readonly IStockService _stockService;

        public DishService(RestautDb2Context context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        private async System.Threading.Tasks.Task ValidateStockForDishAsync(
     string dishName,
     List<DishProductDto> ingredients)
        {
            ingredients ??= new List<DishProductDto>();

            foreach (var ing in ingredients)
            {
                if (ing == null) continue;

                var product = ing.ProductName?.Trim();
                if (string.IsNullOrWhiteSpace(product))
                    continue;

                if (!await _stockService.IsStockSufficientAsync(product, ing.QuantityUsed))
                {
                    throw new InvalidOperationException(
                        $"Stock insuffisant pour le produit '{product}'. Requis : {ing.QuantityUsed}");
                }
            }
        }

        public async Task<IEnumerable<DishDto>> GetAllDishesAsync()
        {
            var dishes = await _context.Dishes
                .AsNoTracking()
                .ToListAsync();

            if (dishes.Count == 0)
                return Enumerable.Empty<DishDto>();

            var dishNames = dishes.Select(d => d.Name).ToList();

            var allIngredients = await _context.DishProducts
                .AsNoTracking()
                .Where(dp => dishNames.Contains(dp.DishName))
                .ToListAsync();

            var ingredientsByDish = allIngredients
                .GroupBy(dp => dp.DishName)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ToDto()).ToList());

            var dtos = dishes.Select(d =>
            {
                var dto = d.ToDto();
                dto.Ingredients = ingredientsByDish.TryGetValue(dto.Name, out var list)
                    ? list
                    : new List<DishProductDto>();
                return dto;
            }).ToList();

            return dtos;
        }

        public async Task<DishDto?> GetDishAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            name = name.Trim();

            var dish = await _context.Dishes
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Name == name);

            if (dish == null) return null;

            var dto = dish.ToDto();

            var ingredients = await _context.DishProducts
                .AsNoTracking()
                .Where(dp => dp.DishName == name)
                .ToListAsync();

            dto.Ingredients = ingredients.Select(dp => dp.ToDto()).ToList();
            return dto;
        }

        public async Task<DishDto> CreateDishAsync(DishDto dto)
        {
            dto.Name = dto.Name?.Trim();

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new InvalidOperationException("Le nom du plat est obligatoire.");

            if (await _context.Dishes.AnyAsync(d => d.Name == dto.Name))
                throw new InvalidOperationException("Ce plat existe déjà.");

            dto.Ingredients ??= new List<DishProductDto>();

            await ValidateStockForDishAsync(dto.Name, dto.Ingredients);

            await using var tx = await _context.Database.BeginTransactionAsync();

            var dish = new Dish
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Ispromotion = dto.IsPromotion,
                Image = dto.Image
            };

            _context.Dishes.Add(dish);

            foreach (var ing in dto.Ingredients)
            {
                _context.DishProducts.Add(new DishProduct
                {
                    DishName = dto.Name,
                    StockProduct = ing.ProductName,
                    QuantityUsed = ing.QuantityUsed
                });
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return dto;
        }

        public async Task<DishDto?> UpdateDishAsync(string currentName, DishDto dto)
        {
            currentName = currentName?.Trim();
            if (string.IsNullOrWhiteSpace(currentName)) return null;

            var dish = await _context.Dishes.FirstOrDefaultAsync(d => d.Name == currentName);
            if (dish == null) return null;

            var requestedName = dto.Name?.Trim();
            if (!string.IsNullOrWhiteSpace(requestedName) && requestedName != currentName)
                throw new InvalidOperationException("Le renommage du plat (clé primaire) n'est pas supporté. Gardez le même nom.");

            dto.Ingredients ??= new List<DishProductDto>();

            await ValidateStockForDishAsync(currentName, dto.Ingredients);

            dish.Description = dto.Description;
            dish.Price = dto.Price;
            dish.Ispromotion = dto.IsPromotion;

            if (dto.Image != null && dto.Image.Length > 0)
                dish.Image = dto.Image;

            var oldLinks = await _context.DishProducts
                .Where(dp => dp.DishName == currentName)
                .ToListAsync();

            _context.DishProducts.RemoveRange(oldLinks);

            foreach (var ing in dto.Ingredients)
            {
                _context.DishProducts.Add(new DishProduct
                {
                    DishName = currentName,
                    StockProduct = ing.ProductName,
                    QuantityUsed = ing.QuantityUsed
                });
            }

            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteDishAsync(string name)
        {
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name)) return false;

            var dish = await _context.Dishes.FirstOrDefaultAsync(d => d.Name == name);
            if (dish == null) return false;

            var usedInOrders = await _context.Orders.AnyAsync(o => o.DishName == name);
            if (usedInOrders)
            {
                throw new InvalidOperationException(
                    "Impossible de supprimer ce plat : il est déjà utilisé dans des commandes. Supprimez d'abord les commandes liées ou désactivez le plat.");
            }

            var links = await _context.DishProducts
                .Where(dp => dp.DishName == name)
                .ToListAsync();

            _context.DishProducts.RemoveRange(links);
            _context.Dishes.Remove(dish);

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<byte[]?> GetDishImageAsync(string name)
        {
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name)) return null;

            return await _context.Dishes
                .AsNoTracking()
                .Where(d => d.Name == name)
                .Select(d => d.Image)
                .FirstOrDefaultAsync();
        }

    }
}
