using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using BC = BCrypt.Net.BCrypt;
using RestauApp.Services.ServiceInterface;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class AuthService : IAuthService
    {
        private readonly RestautDb2Context _context;
        private readonly ITokenService _tokenService;

        public AuthService(RestautDb2Context context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<UserDto?> RegisterAsync(string username, string email, string password, string? phoneNum = null)
        {
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return null; 

            var user = new User
            {
                Username = username,
                Email = email,
                Password = BC.HashPassword(password),
                Role = "client",
                Isemployee = false,
                PhoneNum = phoneNum
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user.ToDto();
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            email = email?.Trim();
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            if (!BC.Verify(password, user.Password)) 
                return null;

            return _tokenService.GenerateToken(user); 
        }

    }
}
