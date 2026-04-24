using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByNameAsync(string name);
        Task<RoleDto> CreateRoleAsync(RoleDto dto);
        Task<RoleDto?> UpdateRoleAsync(string currentName, RoleDto dto);
        Task<bool> DeleteRoleAsync(string name);
    }
}
