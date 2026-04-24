using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IDishProductService
    {
        Task<IEnumerable<DishProductDto>> GetIngredientsForDishAsync(string dishName);
        Task<DishProductDto> AddIngredientToDishAsync(DishProductDto dto);
        Task<bool> RemoveIngredientFromDishAsync(string dishName, string productName);
    }
}
