using AutoMapper;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObjects;

namespace Service
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(brands);
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(int? brandId,int? typeId , ProductSortingOptions sortingOptions)
        {
            var spec = new ProductWithBrandAndTypeSpec(brandId,typeId,sortingOptions);
            var products = await _unitOfWork.GetRepository<Product,int>().GetAllAsync(spec);
            return _mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductType>,IEnumerable<TypeDto>>(types);
        }

        public async Task<ProductDto> GetProductByIdAsync(int Id)
        {
            var spec = new ProductWithBrandAndTypeSpec(Id);
            var product = await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(spec);
            return _mapper.Map<Product,ProductDto>(product);
        }
    }
}
