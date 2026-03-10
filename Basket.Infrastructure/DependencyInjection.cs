using Basket.Domain.Repositories;
using eShop.EventBus;
using eShop.Shared.Models.Common;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBasketInfrastructure(this IServiceCollection services)
        {
            // 注册Redis连接（本地）
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = ConfigurationOptions.Parse("localhost:6379,abortConnect=false");
                return ConnectionMultiplexer.Connect(config);
            });

            // 注册仓储
            services.AddScoped<IBasketRepository, BasketRepository>();

            // 注册事件总线+订阅商品价格变更事件
            services.AddEventBus();
            services.AddScoped<IIntegrationEventHandler<ProductPriceChangedEvent>, BasketRepository>();

            return services;
        }
    }
}
