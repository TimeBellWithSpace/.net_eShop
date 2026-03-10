using Basket.Domain.Models;
using Basket.Domain.Repositories;
using eShop.EventBus;
using eShop.Shared.Models.Common;
using StackExchange.Redis;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Basket.Infrastructure
{
    public class BasketRepository : IBasketRepository, IIntegrationEventHandler<ProductPriceChangedEvent>
    {
        private readonly IDatabase _redisDb;
        private readonly IEventBus _eventBus;
        // 内存池优化：复用缓冲区（核心知识点）
        private readonly ArrayPool<byte> _bytePool = ArrayPool<byte>.Shared;

        public BasketRepository(IConnectionMultiplexer redis, IEventBus eventBus)
        {
            _redisDb = redis.GetDatabase();
            _eventBus = eventBus;
        }

        public async Task DeleteBasketAsync(string userId, CancellationToken ct = default)
        {
            var key = $"basket:{userId}";
            await _redisDb.KeyDeleteAsync(key);
        }

        public async Task<ShoppingCart?> GetBasketAsync(string userId, CancellationToken ct = default)
        {
            var key = $"basket:{userId}";
            var data = await _redisDb.StringGetAsync(key);

            if (data.IsNullOrEmpty) return null;

            // 1. 先转成 byte[]
            byte[] sourceBytes = (byte[])data;
            int length = sourceBytes.Length;

            // 2. 从内存池租数组
            var bytes = _bytePool.Rent(length);
            try
            {
                // 3. 用 Array.Copy 复制（替代不存在的 CopyTo）
                Array.Copy(sourceBytes, 0, bytes, 0, length);
                return JsonSerializer.Deserialize<ShoppingCart>(bytes.AsSpan(0, length));
            }
            finally
            {
                _bytePool.Return(bytes);
            }
        }

        public async Task<ShoppingCart> UpdateBasketAsync(ShoppingCart cart, CancellationToken ct = default)
        {
            var key = $"basket:{cart.UserId}";
            var options = new JsonSerializerOptions { WriteIndented = false };

            // 直接序列化到租用的数组
            var bytes = _bytePool.Rent(4096);
            try
            {
                // 序列化到内存流，使用租用的数组作为缓冲区
                using var memoryStream = new MemoryStream(bytes);

                await JsonSerializer.SerializeAsync(memoryStream, cart, options, ct);

                // 获取实际写入的数据
                var json = memoryStream.ToArray();

                await _redisDb.StringSetAsync(key, json, TimeSpan.FromDays(7));
                return cart;
            }
            finally
            {
                _bytePool.Return(bytes);
            }
        }

        // 处理商品价格变更事件（订阅RabbitMQ）,在DependencyInjection.cs 30行存在问题，先注释
        //public async Task HandleProductPriceChanged(ProductPriceChangedEvent @event)
        //{
        //    // 多线程批量更新所有包含该商品的购物车
        //    var redisResult = await _redisDb.ExecuteAsync("KEYS", "basket:*");

        //    // 正确转换 RedisResult 为字符串数组
        //    var redisKeys = ((RedisValue[])redisResult).Select(v => v.ToString()).ToArray();

        //    await Parallel.ForEachAsync(redisKeys, async (key, ct) =>
        //    {
        //        var cart = await GetBasketAsync(key.Replace("basket:", ""), ct);
        //        if (cart == null) return;

        //        var items = cart.Items.Where(i => i.ProductId == @event.ProductId).ToList();
        //        if (!items.Any()) return;

        //        foreach (var item in items)
        //        {
        //            item.Price = @event.NewPrice;
        //        }
        //        await UpdateBasketAsync(cart, ct);
        //    });
        //}

        public async Task Handle(ProductPriceChangedEvent @event)
        {
            // 多线程批量更新所有包含该商品的购物车
            var redisResult = await _redisDb.ExecuteAsync("KEYS", "basket:*");

            // 正确转换 RedisResult 为字符串数组
            var redisKeys = ((RedisValue[])redisResult).Select(v => v.ToString()).ToArray();

            await Parallel.ForEachAsync(redisKeys, async (key, ct) =>
            {
                var cart = await GetBasketAsync(key.Replace("basket:", ""), ct);
                if (cart == null) return;

                var items = cart.Items.Where(i => i.ProductId == @event.ProductId).ToList();
                if (!items.Any()) return;

                foreach (var item in items)
                {
                    item.Price = @event.NewPrice;
                }
                await UpdateBasketAsync(cart, ct);
            });
        }
    }
}
