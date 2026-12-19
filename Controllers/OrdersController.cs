using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Dtos;
using ProductApi.Interfaces;
using System.Security.Claims;

namespace ProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }
            var orders = await _orderService.GetUserOrdersAsync(userId);
            var response = orders.Select(o => new OrderResponseDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,

                Items = o.Items.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Subtotal = i.Quantity * i.UnitPrice
                }).ToList()
            }).ToList();
            return Ok(response);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }
            var order = await _orderService.GetOrderByIdAsync(id, userId);
            if(order == null)
            {
                return NotFound();
            }
            var response = new OrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,

                Items = order.Items.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Subtotal = i.Quantity * i.UnitPrice
                }).ToList()

            };
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult>CreateOrder(CreateOrderDto request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }
            try
            {
                var order = await _orderService.CreateOrderAsync(userId, request);
                var response = new OrderResponseDto
                {
                    Id = order.Id,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,

                    Items = order.Items.Select(i => new OrderItemResponseDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Subtotal = i.Quantity * i.UnitPrice
                    }).ToList()

                };
                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = order.Id },
                    response);
            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult>UpdateOrderStatus(int id, [FromBody]UpdateOrderStatusDto request)
        {
            try
            {
                var updated = await _orderService.UpdateOrderStatusAsync(id, request.Status);
                if (!updated)
                {
                    return NotFound(new {message = "Order not found"});

                }
                return NoContent();
            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });

            }
        }

    }
}
