using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class RoleService : IRoleService
    {
        private readonly RestautDb2Context _context;

        public RoleService(RestautDb2Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _context.Roles.ToListAsync();
            return roles.Select(r => r.ToDto());
        }

        public async Task<RoleDto?> GetRoleByNameAsync(string name)
        {
            var role = await _context.Roles.FindAsync(name);
            return role?.ToDto();
        }

        public async Task<RoleDto> CreateRoleAsync(RoleDto dto)
        {
            if (await _context.Roles.AnyAsync(r => r.Name == dto.Name))
                throw new InvalidOperationException($"Le rôle '{dto.Name}' existe déjà.");

            var role = new Role { Name = dto.Name };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role.ToDto();
        }

        public async Task<RoleDto?> UpdateRoleAsync(string currentName, RoleDto dto)
        {
            var role = await _context.Roles.FindAsync(currentName);
            if (role == null) return null;

            if (dto.Name != currentName && await _context.Roles.AnyAsync(r => r.Name == dto.Name))
                throw new InvalidOperationException($"Le rôle '{dto.Name}' existe déjà.");

            role.Name = dto.Name;
            await _context.SaveChangesAsync();
            return role.ToDto();
        }

        public async Task<bool> DeleteRoleAsync(string name)
        {
            var role = await _context.Roles.FindAsync(name);
            if (role == null) return false;

            if (await _context.Users.AnyAsync(u => u.Role == name))
                throw new InvalidOperationException($"Impossible de supprimer le rôle '{name}' : il est utilisé par des utilisateurs.");

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
