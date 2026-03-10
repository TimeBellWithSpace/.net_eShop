using Basket.Domain.Models;
using Basket.Domain.Repositories;
using eShop.Shared.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace Basket.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketRepository _basketRepo;

        public BasketsController(IBasketRepository basketRepo)
        {
            _basketRepo = basketRepo;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<ApiResponse<ShoppingCart>>> GetBasket(string userId, CancellationToken ct)
        {
            var basket = await _basketRepo.GetBasketAsync(userId, ct);
            return Ok(ApiResponse<ShoppingCart>.Ok(basket ?? new ShoppingCart { UserId = userId }));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ShoppingCart>>> UpdateBasket([FromBody] ShoppingCart cart, CancellationToken ct)
        {
            var updated = await _basketRepo.UpdateBasketAsync(cart, ct);
            return Ok(ApiResponse<ShoppingCart>.Ok(updated));
        }

        [HttpDelete("{userId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBasket(string userId, CancellationToken ct)
        {
            await _basketRepo.DeleteBasketAsync(userId, ct);
            return Ok(ApiResponse<bool>.Ok(true));
        }
    }
}
