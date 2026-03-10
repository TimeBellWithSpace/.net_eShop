using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eShop.EventBus
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddEventBus(this IServiceCollection services) 
        {
            services.AddSingleton<IEventBus,EventBusRabbitMQ>();//	全局唯一实例，应用启动到停止只创建一次
            return services;
        }
    }
}
