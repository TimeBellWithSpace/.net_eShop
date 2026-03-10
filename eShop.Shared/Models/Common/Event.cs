using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eShop.Shared.Models.Common
{
    /// <summary>
    /// 所有事件的基类（RabbitMQ通信用）
    /// </summary>
    public abstract class IntegrationEvent
    {
        public Guid Id { get; } = Guid.NewGuid();
        public DateTime CreationTime { get; } = DateTime.UtcNow;
    }
    /// <summary>
    /// 商品价格变更事件
    /// </summary>
    public class ProductPriceChangedEvent : IntegrationEvent
    {
        public int ProductId { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
    }
    /// <summary>
    /// 下单事件
    /// </summary>
    public class OrderCreatedEvent : IntegrationEvent
    {
        public Guid OrderId { get; set;}
        public string UserId { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();
    }
    public class  OrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; } 

    }

}
