using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int orderId, int userId);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task AddAsync(Order order);
        Task SaveChangesAsync();
    }
}
