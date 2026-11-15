using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByEmailAsync(string email);
        Task AddAsync(AppUser user);
        Task SaveChangesAsync();
    }
}
