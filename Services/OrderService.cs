using ProductApi.Interfaces;
using ProductApi.Models;

namespace ProductApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task<Order?> GetOrderByIdAsync(int orderId, int userId)
        {
            return await _orderRepository.GetByIdAsync(orderId, userId);
        }

        public async Task<IEnumerable<Order?>> GetUserOrdersAsync(int userId)
        {
            return await _orderRepository.GetOrdersByUserIdAsync(userId);
        }
    }
}
