using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs.Auth;
using RestautAppFinal.Services.ServiceInterface;


namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userDto = await _authService.RegisterAsync(
                request.Username,
                request.Email,
                request.Password,
                request.PhoneNum
            );

            if (userDto == null)
                return BadRequest("Cet email est déjà utilisé.");

            return Ok(userDto);
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = await _authService.LoginAsync(request.Email, request.Password);

            if (token == null)
                return NotFound("Email ou mot de passe incorrect.");

            return Ok(new { Token = token });
        }
    }
}