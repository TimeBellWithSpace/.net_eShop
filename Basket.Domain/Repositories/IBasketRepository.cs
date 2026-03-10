using Basket.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Domain.Repositories
{
    public interface IBasketRepository
    {
        Task<ShoppingCart?> GetBasketAsync(string userId, CancellationToken ct = default);
        Task<ShoppingCart> UpdateBasketAsync(ShoppingCart cart, CancellationToken ct = default);
        Task DeleteBasketAsync(string userId, CancellationToken ct = default);
    }
}
