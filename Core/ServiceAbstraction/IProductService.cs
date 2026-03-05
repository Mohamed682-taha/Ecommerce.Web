using Shared;
using Shared.DataTransferObjects.ProductModelsDto;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        //Get all products
        Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams);
        //Get product by id
        Task<ProductDto> GetProductByIdAsync(int Id);
        //Get all brands
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        //Get all types
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
