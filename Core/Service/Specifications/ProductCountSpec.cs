using DomainLayer.Models.ProductModels;
using Shared;

namespace Service.Specifications
{
    class ProductCountSpec : BaseSpecifications<Product,int>
    {
        public ProductCountSpec(ProductQueryParams queryParams) : base(p =>
            (
                ( !queryParams.brandId.HasValue || p.BrandId == queryParams.brandId )
                && ( !queryParams.typeId.HasValue || p.TypeId == queryParams.typeId )
                && (
                    string.IsNullOrWhiteSpace(queryParams.searchValue)
                    || p.Name.ToLower().Contains(queryParams.searchValue!.ToLower())
                )
            ))
        {

        }
    }
}
