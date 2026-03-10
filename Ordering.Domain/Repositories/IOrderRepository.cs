using Ordering.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default);
        Task<List<Order>> GetOrdersByUserIdAsync(string userId, CancellationToken ct = default);
        Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken ct = default);
    }
}
