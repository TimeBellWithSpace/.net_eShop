using eShop.EventBus;
using eShop.Shared.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddOrderingInfrastructure(this IServiceCollection services, string connectionString)
        {
            // 注册DbContext
            services.AddDbContext<OrderingDbContext>(options =>
                options.UseSqlServer(connectionString));

            // 注册仓储
            services.AddScoped<IOrderRepository, OrderRepository>();

            // 注册事件总线+订阅订单事件
            services.AddEventBus();
            services.AddScoped<IIntegrationEventHandler<OrderCreatedEvent>, OrderRepository>();

            return services;
        }
    }
}
