using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using eShop.Shared.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepo;
        public ProductsController(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<Product>>>> GetAll(CancellationToken ct)
        {
            var products = await _productRepo.GetAllAsync(ct);
            return Ok(ApiResponse<List<Product>>.Ok(products));
        }

        [HttpPatch("{id}/price")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdatePrice(int id, [FromBody] decimal newPrice, CancellationToken ct)
        {
            await _productRepo.UpdatePriceAsync(id, newPrice, ct);
            return Ok(ApiResponse<bool>.Ok(true));
        }
    }
}
