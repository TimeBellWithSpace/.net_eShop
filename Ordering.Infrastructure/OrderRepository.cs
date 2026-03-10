using eShop.EventBus;
using eShop.Shared.Models.Common;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Ordering.Infrastructure
{
    public class OrderRepository : IOrderRepository, IIntegrationEventHandler<OrderCreatedEvent>
    {
        private readonly OrderingDbContext _dbContext;
        private readonly IEventBus _eventBus;
        // 多线程数据流管道（核心优化）
        private readonly ActionBlock<Order> _orderProcessingBlock;

        public OrderRepository(OrderingDbContext dbContext, IEventBus eventBus)
        {
            _dbContext = dbContext;
            _eventBus = eventBus;

            // 初始化多线程处理管道（最大并发数=CPU核心数）
            _orderProcessingBlock = new ActionBlock<Order>(
                async order => await ProcessOrderAsync(order),
                new ExecutionDataflowBlockOptions
                {
                    MaxDegreeOfParallelism = Environment.ProcessorCount
                });
        }

        // 多线程处理订单（核心逻辑）
        private async Task ProcessOrderAsync(Order order)
        {
            // 模拟库存检查、支付验证等耗时操作
            await Task.Delay(100);

            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();

            // 发布订单创建事件
            await _eventBus.PublishAsync(new OrderCreatedEvent
            {
                OrderId = order.Id,
                UserId = order.UserId,
                Items = order.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            });
        }
        public async Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default)
        {
            // 提交到数据流管道（异步处理）
            await _orderProcessingBlock.SendAsync(order, ct);
            return order;
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(string userId, CancellationToken ct = default)
        {
            return await _dbContext.Orders
           .Include(o => o.Items)
           .Where(o => o.UserId == userId)
           .ToListAsync(ct);
        }

        public async Task Handle(OrderCreatedEvent @event)
        {
            // 记录订单日志（多线程）
            await Task.Run(() =>
            {
                Console.WriteLine($"订单 {@event.OrderId} 已创建，用户：{@event.UserId}");
            });
        }

        public async Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken ct = default)
        {
            var order = await _dbContext.Orders.FindAsync(new object[] { orderId }, ct);
            if (order == null) return;

            order.Status = status;
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
