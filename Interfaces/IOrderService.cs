using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IOrderService
    {
        Task<Order?> GetOrderByIdAsync(int orderId, int userId);
        Task<IEnumerable<Order?>> GetUserOrdersAsync(int userId);

    }
}
