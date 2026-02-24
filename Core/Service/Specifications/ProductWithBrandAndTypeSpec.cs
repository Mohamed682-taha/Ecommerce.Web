using DomainLayer.Models;
using Shared;

namespace Service.Specifications
{
    class ProductWithBrandAndTypeSpec : BaseSpecifications<Product,int>
    {
        //For => get all products
        public ProductWithBrandAndTypeSpec(int? brandId,int? typeId,ProductSortingOptions sortingOptions) : base(p =>
            ( !brandId.HasValue || p.BrandId == brandId ) && ( !typeId.HasValue || p.TypeId == typeId ))
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);

            switch ( sortingOptions )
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
        }

        //For => get product by id
        public ProductWithBrandAndTypeSpec(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }

    }
}
