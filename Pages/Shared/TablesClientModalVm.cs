using RestautAppFinal.DTOs;

namespace RestautAppFinal.Pages.Shared
{
    public class TablesClientModalVm
    {
        public List<TableDto> AvailableTables { get; set; } = new();
        public List<TableDto> MyTables { get; set; } = new();
        public bool IsAuthenticated { get; set; }
    }
}
