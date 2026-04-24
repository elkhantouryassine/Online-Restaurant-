using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;
        private readonly IUserService _userService;

        public StocksController(IStockService stockService,IUserService userService)
        {
            _stockService = stockService;
            _userService = userService;
        }

        private async Task EnsureManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException();

            var user = await _userService.GetUserByIdAsync(userId);
            if (user?.Role != "Manager")
                throw new UnauthorizedAccessException("Accès réservé au Manager.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockDto>>> GetAll()
        {
            await EnsureManagerAsync();
            return Ok(await _stockService.GetAllStocksAsync());
        }

        [HttpGet("{product}")]
        public async Task<ActionResult<StockDto>> Get(string product)
        {
            await EnsureManagerAsync();
            var stock = await _stockService.GetStockAsync(product);
            return stock == null ? NotFound() : Ok(stock);
        }

        [HttpPost]
        public async Task<ActionResult<StockDto>> Create(StockDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var stock = await _stockService.CreateStockAsync(dto);
                return CreatedAtAction(nameof(Get), new { product = stock.Product }, stock);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{currentProduct}")]
        public async Task<ActionResult<StockDto>> Update(string currentProduct, StockDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var stock = await _stockService.UpdateStockAsync(currentProduct, dto);
                return stock == null ? NotFound() : Ok(stock);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{product}")]
        public async Task<IActionResult> Delete(string product)
        {
            await EnsureManagerAsync();
            try
            {
                var result = await _stockService.DeleteStockAsync(product);
                return result ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }


}
