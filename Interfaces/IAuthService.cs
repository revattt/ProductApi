using ProductApi.Dtos;
using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<AppUser?> ValidateCredentialsAsync(LoginDto dto);
    }
}
