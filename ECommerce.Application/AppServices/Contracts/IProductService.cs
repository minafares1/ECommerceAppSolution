using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface IProductService
    {
        Task<Result<ProductDTO>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<PaginatedResult<ProductDTO>>> GetAllProductsAsync(ProductQueryParameters queryParameters, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDTO>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDTO>>> GetAllTypesAsync(CancellationToken ct = default);

    }
}
