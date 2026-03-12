using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObjects.ProductModelsDto;

namespace Service
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(brands);
        }

        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var spec = new ProductWithBrandAndTypeSpec(queryParams);
            var repo = _unitOfWork.GetRepository<Product,int>();
            var products = await repo.GetAllAsync(spec);
            var productsDto = _mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>>(products);
            var productsCount = productsDto.Count();
            var countSpec = new ProductCountSpec(queryParams);
            var totalCount = await repo.CountAsync(countSpec);
            return new PaginatedResult<ProductDto>(productsCount,queryParams.PageIndex,totalCount,productsDto);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductType>,IEnumerable<TypeDto>>(types);
        }

        public async Task<ProductDto> GetProductByIdAsync(int Id)
        {
            var spec = new ProductWithBrandAndTypeSpec(Id);
            var product = await _unitOfWork.GetRepository<Product,int>().GetEntityAsync(spec);
            if ( product is null )
                throw new ProductNotFound(Id);
            return _mapper.Map<Product,ProductDto>(product);
        }
    }
}
