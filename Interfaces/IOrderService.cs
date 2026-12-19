using ProductApi.Dtos;
using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IOrderService
    {
        Task<Order?> GetOrderByIdAsync(int orderId, int userId);
        Task<IEnumerable<Order?>> GetUserOrdersAsync(int userId);
        Task<Order> CreateOrderAsync(int userId, CreateOrderDto request);
        Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);

    }
}
