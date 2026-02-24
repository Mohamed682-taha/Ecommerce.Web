using Shared;
using Shared.DataTransferObjects;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        //Get all products
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(int? brandId,int? typeId , ProductSortingOptions sortingOptions);
        //Get product by id
        Task<ProductDto> GetProductByIdAsync(int Id);
        //Get all brands
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        //Get all types
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
