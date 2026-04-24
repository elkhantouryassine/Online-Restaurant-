using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface ITableService
    {
        // --- Admin ---
        Task<IEnumerable<TableDto>> GetAllTablesAsync();
        Task<TableDto?> GetTableAsync(int tableNum);
        Task<TableDto> CreateTableAsync(TableDto dto);
        Task<TableDto?> UpdateTableAvailabilityAsync(int tableNum, bool isAvailable);
        Task<bool> DeleteTableAsync(int tableNum);

        // --- Client ---
        Task<TableDto?> ReserveTableAsync(int tableNum, int userId);
        Task<TableDto?> ReleaseTableAsync(int tableNum, int userId);
        Task<bool> IsTableAvailableAsync(int tableNum);
        Task<TableDto?> ReserveFirstAvailableTableAsync(int userId);
        Task<List<TableDto>> GetTablesForUserAsync(int userId);
        Task<List<TableDto>> GetAvailableTablesAsync();

    }
}
