using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public RolesController(IRoleService roleService, IUserService userService)
        {
            _roleService = roleService;
            _userService = userService;
        }
        private async Task EnsureAdminAsync()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var id) || !await _userService.IsUserAdminAsync(id))
                throw new UnauthorizedAccessException("Accès réservé aux administrateurs.");
        }

        [HttpGet("GetRoles")]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
        {
            await EnsureAdminAsync();
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("GetRoleByName")]
        public async Task<ActionResult<RoleDto>> GetByName(string name)
        {
            await EnsureAdminAsync();
            var role = await _roleService.GetRoleByNameAsync(name);
            if (role == null) return NotFound();
            return Ok(role);
        }

        [HttpPost("CreateRole")]
        public async Task<ActionResult<RoleDto>> Create(RoleDto dto)
        {
            await EnsureAdminAsync();
            try
            {
                var role = await _roleService.CreateRoleAsync(dto);
                return CreatedAtAction(nameof(GetByName), new { name = role.Name }, role);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateRole")]
        public async Task<ActionResult<RoleDto>> Update(string currentName, RoleDto dto)
        {
            await EnsureAdminAsync();
            try
            {
                var role = await _roleService.UpdateRoleAsync(currentName, dto);
                if (role == null) return NotFound();
                return Ok(role);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteRole")]
        public async Task<IActionResult> Delete(string name)
        {
            await EnsureAdminAsync();
            try
            {
                var result = await _roleService.DeleteRoleAsync(name);
                if (!result) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
