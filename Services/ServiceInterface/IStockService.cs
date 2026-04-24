using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IStockService
    {
        Task<IEnumerable<StockDto>> GetAllStocksAsync();
        Task<StockDto?> GetStockAsync(string product);
        Task<StockDto> CreateStockAsync(StockDto dto);
        Task<StockDto?> UpdateStockAsync(string currentProduct, StockDto dto);
        Task<bool> DeleteStockAsync(string product);
        Task<bool> IsStockSufficientAsync(string product, int requiredQuantity);
        Task<List<string>> GetAllProductNamesAsync();
    }
}
