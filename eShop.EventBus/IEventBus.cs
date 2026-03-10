using eShop.Shared.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eShop.EventBus
{
    public interface IEventBus
    {
        //发布事件
        Task PublishAsync(IntegrationEvent @event);
        //订阅事件
        void Subscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>;
    }
    /// <summary>
    /// 事件处理器接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IIntegrationEventHandler<in T>
        where T : IntegrationEvent
    {
        Task Handle(T @event);
    }

}
