using ECommerce.API.Attributes;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsControllar : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsControllar(IProductService productService)
        {
            _productService = productService;
        }
        //Get All Pruducts
        [HttpGet]
        [RedisCache(120)]
        
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts([FromQuery] ProductQueryParameters queryParameters, CancellationToken ct)
        {
           var result = await _productService.GetAllProductsAsync(queryParameters, ct);
             return ToActionResult(result);
        }
        //Get pruduct ById
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id, CancellationToken ct)
        {
            var result = await _productService.GetProductByIdAsync(id, ct);
             return ToActionResult<ProductDTO>(result);
           
        }

        //Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDTO>>> GetAllBrands(CancellationToken ct)
        {
            return ToActionResult<IReadOnlyList<BrandDTO>>(await _productService.GetAllBrandsAsync(ct));
        }
        //Get all types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDTO>>> GetAllTypes(CancellationToken ct)
        {
            return ToActionResult<IReadOnlyList<TypeDTO>>(await _productService.GetAllTypesAsync(ct));
        }

    }
}
