using eShop.Shared.Models.Common;
using Microsoft.AspNetCore.Mvc;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;

namespace Ordering.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;

        public OrdersController(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Order>>> CreateOrder([FromBody] Order order, CancellationToken ct)
        {
            var created = await _orderRepo.CreateOrderAsync(order, ct);
            return Ok(ApiResponse<Order>.Ok(created));
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<ApiResponse<List<Order>>>> GetOrders(string userId, CancellationToken ct)
        {
            var orders = await _orderRepo.GetOrdersByUserIdAsync(userId, ct);
            return Ok(ApiResponse<List<Order>>.Ok(orders));
        }

        [HttpPatch("{orderId}/status")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(Guid orderId, [FromBody] OrderStatus status, CancellationToken ct)
        {
            await _orderRepo.UpdateOrderStatusAsync(orderId, status, ct);
            return Ok(ApiResponse<bool>.Ok(true));
        }
    }
}
