using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductControllar : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductControllar(IProductService productService)
        {
            _productService = productService;
        }
        //Get All Pruducts
        [HttpGet]
        public async Task<ActionResult<Result<IReadOnlyList<ProductDTO>>>> GetAllProducts(CancellationToken ct)
        {
           var result = await _productService.GetAllProductsAsync(ct);
             return Ok(result);
        }
        //Get pruduct ById
        [HttpGet("{id}")]
        public async Task<ActionResult<Result<ProductDTO>>> GetProductById(int id, CancellationToken ct)
        {
            var result = await _productService.GetProductByIdAsync(id, ct);
             return Ok(result);
           
        }

        //Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<Result<IReadOnlyList<BrandDTO>>>> GetAllBrands(CancellationToken ct)
        {
            return Ok(await _productService.GetAllBrandsAsync(ct));
        }
        //Get all types
        [HttpGet("types")]
        public async Task<ActionResult<Result<IReadOnlyList<TypeDTO>>>> GetAllTypes(CancellationToken ct)
        {
            return Ok(await _productService.GetAllTypesAsync(ct));
        }

    }
}
