using ECommerce.Application.Common;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        //Get All
        public ProductWithTypeAndBrandSpecs(ProductQueryParameters queryParameters) 
            : base(p => (!queryParameters.BrandId.HasValue || p.BrandId == queryParameters.BrandId.Value)
                     && (!queryParameters.TypeId.HasValue  || p.TypeId == queryParameters.TypeId.Value)
                     && (string.IsNullOrWhiteSpace(queryParameters.SearchValue) || p.Name.ToLower().Contains(queryParameters.SearchValue.ToLower())))
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
            switch(queryParameters.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;
            } 
            
            ApplyPagination(queryParameters.PageSize, queryParameters.PageIndex);
        }
        //Get By Id
        public ProductWithTypeAndBrandSpecs(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
