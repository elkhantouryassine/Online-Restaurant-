using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IAuthService
    {
        Task<UserDto?> RegisterAsync(string username, string email, string password, string? phoneNum = null);
        Task<string?> LoginAsync(string email, string password);
    }
}
