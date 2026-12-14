using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Services
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<Result<PaginatedResult<ProductDTO>>> GetAllProductsAsync(ProductQueryParameters queryParameters, CancellationToken ct = default)
        {
            var specs = new ProductWithTypeAndBrandSpecs(queryParameters);
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(specs, ct);


            var countOfAllProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecification(queryParameters), ct);
            var result = new PaginatedResult<ProductDTO>(queryParameters.PageIndex,
                                                        queryParameters.PageSize,
                                                        countOfAllProducts,
                                                        _mapper.Map<IReadOnlyList<ProductDTO>>(products));
          
            
            return Result<PaginatedResult<ProductDTO>>.Ok(result);
        }


        public async Task<Result<IReadOnlyList<BrandDTO>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<BrandDTO>>(brands);
            return  Result<IReadOnlyList<BrandDTO>>.Ok(data);
        }

        public async Task<Result<IReadOnlyList<TypeDTO>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<TypeDTO>>(types);
            return Result<IReadOnlyList<TypeDTO>>.Ok(data);
        }

       

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var specs = new ProductWithTypeAndBrandSpecs(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specs, id, ct);
            if (product is null)
                return Result<ProductDTO>.Fail(Error.NotFound("Product.NotFound", $"Product with ID {id} not found."));
           
            return _mapper.Map<ProductDTO>(product);
        }

       
    }
}
