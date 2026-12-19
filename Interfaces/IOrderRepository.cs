using ProductApi.Entities;
using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int orderId, int userId);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task<List<Product>> GetProductsByIdsAsync(List<int> productIds);
        Task<Order?> GetByIdForUpdateAsync(int orderId);
        Task CreateOrderAsync(Order order);
        Task AddAsync(Order order);
        Task SaveChangesAsync();
    }
}
