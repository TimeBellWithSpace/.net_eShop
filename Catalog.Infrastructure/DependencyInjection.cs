using Catalog.Domain.Repositories;
using eShop.EventBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services, string connectionString)
        {
            // 注册DbContext（本地SQL Server LocalDB）
            services.AddDbContext<CatalogDbContext>(options =>
                options.UseSqlServer(connectionString));

            // 注册仓储
            services.AddScoped<IProductRepository, ProductRepository>();

            // 注册事件总线
            services.AddEventBus();

            return services;
        }
    }
}
