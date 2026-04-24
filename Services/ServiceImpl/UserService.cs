using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class UserService : IUserService
    {
        private readonly RestautDb2Context _context;

        public UserService(RestautDb2Context context)
        {
            _context = context;
        }

        private static UserDto ToSafeDto(User user) => DtoMapper.ToDto(user);

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            return users.Select(ToSafeDto).ToList();
        }

        public async Task<IEnumerable<UserDto>> GetAdminsAsync()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Where(u => u.Role == "Admin")
                .ToListAsync();

            return users.Select(ToSafeDto).ToList();
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            return user == null ? null : ToSafeDto(user);
        }

        public async Task<UserDto> CreateUserAsync(UserDto dto)
        {
            dto.Username = dto.Username?.Trim();
            dto.Email = dto.Email?.Trim();

            if (string.IsNullOrWhiteSpace(dto.Username))
                throw new InvalidOperationException("Username obligatoire.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new InvalidOperationException("Email obligatoire.");
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new InvalidOperationException("Mot de passe obligatoire.");

            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                throw new InvalidOperationException("Ce nom d'utilisateur existe déjà.");
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new InvalidOperationException("Cet email existe déjà.");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = hashedPassword,
                Role = dto.Role,
                Isemployee = dto.IsEmployee,
                PhoneNum = dto.PhoneNum
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return ToSafeDto(user);
        }

        public async Task<UserDto?> UpdateUserAsync(int id, UserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            dto.Username = dto.Username?.Trim();
            dto.Email = dto.Email?.Trim();

            if (string.IsNullOrWhiteSpace(dto.Username))
                throw new InvalidOperationException("Username obligatoire.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new InvalidOperationException("Email obligatoire.");

            if (dto.Username != user.Username && await _context.Users.AnyAsync(u => u.Username == dto.Username))
                throw new InvalidOperationException("Ce nom d'utilisateur existe déjà.");
            if (dto.Email != user.Email && await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new InvalidOperationException("Cet email existe déjà.");

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.Role = dto.Role;
            user.Isemployee = dto.IsEmployee;
            user.PhoneNum = dto.PhoneNum;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();
            return ToSafeDto(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsUserAdminAsync(int userId)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
            return user != null && user.Role == "Admin";
        }
    }
}
