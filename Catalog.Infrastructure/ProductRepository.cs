using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using eShop.EventBus;
using eShop.Shared.Models.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Infrastructure
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _dbContext;
        private readonly IEventBus _eventBus;
        public ProductRepository(CatalogDbContext dbContext, IEventBus eventBus)
        {
            _dbContext = dbContext;
            _eventBus = eventBus;
        }
        public async Task<List<Product>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Products.ToListAsync(ct);
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task UpdatePriceAsync(int id, decimal newPrice, CancellationToken ct = default)
        {
            var product = await GetByIdAsync(id, ct);
            if (product == null) return;

            var oldPrice = product.Price;
            product.Price = newPrice;
            await _dbContext.SaveChangesAsync(ct);

            // 发布价格变更事件（RabbitMQ）
            await _eventBus.PublishAsync(new ProductPriceChangedEvent
            {
                ProductId = id,
                NewPrice = newPrice,
                OldPrice = oldPrice
            });
        }
    }
}
