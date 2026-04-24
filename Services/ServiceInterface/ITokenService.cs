using RestautAppFinal.Models;

namespace RestauApp.Services.ServiceInterface
{
    public interface ITokenService
    {
        string? GenerateToken(User user);
    }
}
