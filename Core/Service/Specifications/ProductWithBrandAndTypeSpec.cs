using DomainLayer.Models.ProductModels;
using Shared;

namespace Service.Specifications
{
    class ProductWithBrandAndTypeSpec : BaseSpecifications<Product,int>
    {
        //For => get all products
        public ProductWithBrandAndTypeSpec(ProductQueryParams queryParams) : base(p =>
            (
                ( !queryParams.brandId.HasValue || p.BrandId == queryParams.brandId )
                && ( !queryParams.typeId.HasValue || p.TypeId == queryParams.typeId )
                && (
                    string.IsNullOrWhiteSpace(queryParams.searchValue)
                    || p.Name.ToLower().Contains(queryParams.searchValue!.ToLower())
                )
            ))
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);

            switch ( queryParams.sortingOptions )
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                default:
                    break;
            }
            AddPagination(queryParams.PageSize,queryParams.PageIndex);
        }

        //For => get product by id
        public ProductWithBrandAndTypeSpec(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }

    }
}
