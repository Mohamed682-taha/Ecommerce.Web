using DomainLayer.Models;

namespace Service.Specifications
{
    class ProductWithBrandAndTypeSpec : BaseSpecifications<Product,int>
    {
        //For => get all products
        public ProductWithBrandAndTypeSpec(int? brandId,int? typeId) : base(p =>
            ( !brandId.HasValue || p.BrandId == brandId ) && ( !typeId.HasValue || p.TypeId == typeId ))
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }

        //For => get product by id
        public ProductWithBrandAndTypeSpec(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }

    }
}
