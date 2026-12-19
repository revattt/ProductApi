using ProductApi.Dtos;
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

        public async Task<Order> CreateOrderAsync(int userId, CreateOrderDto request)
        {
            if(request.Items == null || request.Items.Count == 0)
            {
                throw new InvalidOperationException("An order must contain atleast one item.");
            }
            var productIds = request.Items.Select(i => i.ProductId).ToList();
            if(productIds.Distinct().Count() != productIds.Count)
            {
                throw new InvalidOperationException("Duplicate products are not allowed.");
            }
            var products = await _orderRepository.GetProductsByIdsAsync(productIds);
            if(products.Count != productIds.Count)
            {
                throw new InvalidOperationException("One or more products do not exist.");
            }
            decimal totalAmount = 0;
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending"
            };

            foreach(var items in request.Items)
            {
                var product = products.First(p => p.Id == items.ProductId);
                if(product.Stock < items.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product: {product.Name}");
                }
                totalAmount += product.Price * items.Quantity;
                product.Stock -= items.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = items.Quantity,
                    UnitPrice = product.Price
                });
            }
            order.TotalAmount = totalAmount;
            await _orderRepository.CreateOrderAsync(order);
            return order;

        }

        public async Task<Order?> GetOrderByIdAsync(int orderId, int userId)
        {
            return await _orderRepository.GetByIdAsync(orderId, userId);
        }

        public async Task<IEnumerable<Order?>> GetUserOrdersAsync(int userId)
        {
            return await _orderRepository.GetOrdersByUserIdAsync(userId);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var order = await _orderRepository.GetByIdForUpdateAsync(orderId);
            if(order == null)
            {
                return false;
            }
            var allowedTransitions = new Dictionary<string, string[]>
            {
                {"Pending", new[] {"Processing", "Cancelled"} },
                {"Processing", new[] {"Shipped", "Cancelled"} },
                {"Shipped", new[] {"Deliverd"} },
                {"Delivered", Array.Empty<string>() },
                {"Cancelled", Array.Empty<string>() }
            };
            var requestedStatus = allowedTransitions.Keys
                .FirstOrDefault(s => s.Equals(newStatus.Trim(), StringComparison.OrdinalIgnoreCase));
            if(requestedStatus == null)
            {
                throw new InvalidOperationException("Invalid order status.");
            }
            if (!allowedTransitions.TryGetValue(order.Status, out var nextStatuses) || 
                !nextStatuses.Contains(requestedStatus))
            {
                throw new InvalidOperationException($"Order cannot transition from {order.Status} to {requestedStatus}");
            }
            order.Status = requestedStatus;
            await _orderRepository.SaveChangesAsync();
            return true;
            
        }
    }
}
