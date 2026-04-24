using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IDishService
    {
        Task<IEnumerable<DishDto>> GetAllDishesAsync();
        Task<DishDto?> GetDishAsync(string name);
        Task<DishDto> CreateDishAsync(DishDto dto);
        Task<DishDto?> UpdateDishAsync(string currentName, DishDto dto);
        Task<bool> DeleteDishAsync(string name);
        Task<byte[]> GetDishImageAsync(string name);
    }
}
