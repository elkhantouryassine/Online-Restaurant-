using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/adminTables/[controller]")]
    [Authorize]
    public class AdminTablesController : ControllerBase
    {
        private readonly ITableService _tableService;
        private readonly IUserService _userService;

        public AdminTablesController(ITableService tableService, IUserService userService)
        {
            _tableService = tableService;
            _userService = userService;
        }

        private async Task EnsureAdminAsync()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var id) || !await _userService.IsUserAdminAsync(id))
                throw new UnauthorizedAccessException("Accès réservé aux administrateurs.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TableDto>>> GetAll()
        {
            await EnsureAdminAsync();
            return Ok(await _tableService.GetAllTablesAsync());
        }

        [HttpGet("{tableNum}")]
        public async Task<ActionResult<TableDto>> Get(int tableNum)
        {
            await EnsureAdminAsync();
            var table = await _tableService.GetTableAsync(tableNum);
            return table == null ? NotFound() : Ok(table);
        }

        [HttpPost]
        public async Task<ActionResult<TableDto>> Create(TableDto dto)
        {
            await EnsureAdminAsync();
            try
            {
                var table = await _tableService.CreateTableAsync(dto);
                return CreatedAtAction(nameof(Get), new { tableNum = table.TableNum }, table);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{tableNum}/availability")]
        public async Task<ActionResult<TableDto>> SetAvailability(int tableNum, [FromBody] bool isAvailable)
        {
            await EnsureAdminAsync();
            var table = await _tableService.UpdateTableAvailabilityAsync(tableNum, isAvailable);
            return table == null ? NotFound() : Ok(table);
        }

        [HttpDelete("{tableNum}")]
        public async Task<IActionResult> Delete(int tableNum)
        {
            await EnsureAdminAsync();
            var result = await _tableService.DeleteTableAsync(tableNum);
            return result ? NoContent() : NotFound();
        }
    }
}
