namespace RestauAppFinal.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using RestautAppFinal.DTOs;
    using RestautAppFinal.Services.ServiceInterface;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientTablesController : ControllerBase
    {
        private readonly ITableService _tableService;

        public ClientTablesController(ITableService tableService)
        {
            _tableService = tableService;
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userId ?? throw new UnauthorizedAccessException());
        }

        [HttpGet("{tableNum}")]
        public async Task<ActionResult<TableDto>> GetTable(int tableNum)
        {
            var table = await _tableService.GetTableAsync(tableNum);
            return table == null ? NotFound() : Ok(table);
        }

        [HttpPost("{tableNum}/reserve")]
        public async Task<ActionResult<TableDto>> Reserve(int tableNum)
        {
            var userId = GetCurrentUserId();
            var table = await _tableService.ReserveTableAsync(tableNum, userId);
            return table == null ? BadRequest("Table indisponible ou inexistante.") : Ok(table);
        }

        [HttpPost("{tableNum}/release")]
        public async Task<ActionResult<TableDto>> Release(int tableNum)
        {
            var userId = GetCurrentUserId();
            var table = await _tableService.ReleaseTableAsync(tableNum, userId);
            return table == null ? BadRequest("Vous ne pouvez pas libérer cette table.") : Ok(table);
        }

        [HttpGet("{tableNum}/available")]
        public async Task<ActionResult<bool>> IsAvailable(int tableNum)
        {
            var available = await _tableService.IsTableAvailableAsync(tableNum);
            return Ok(available);
        }
    }
}
