using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Security.Claims;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        private async Task EnsureAdminAsync()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var id) || !await _userService.IsUserAdminAsync(id))
                throw new UnauthorizedAccessException("Accès réservé aux administrateurs.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            await EnsureAdminAsync();
            return Ok(await _userService.GetAllUsersAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            await EnsureAdminAsync();
            var user = await _userService.GetUserByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(UserDto dto)
        {
            await EnsureAdminAsync();
            try
            {
                var created = await _userService.CreateUserAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> Update(int id, UserDto dto)
        {
            await EnsureAdminAsync();
            try
            {
                var updated = await _userService.UpdateUserAsync(id, dto);
                return updated == null ? NotFound() : Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await EnsureAdminAsync();
            var result = await _userService.DeleteUserAsync(id);
            return result ? NoContent() : NotFound();
        }

    }
}
