using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
