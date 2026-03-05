using AutoMapper;
using DomainLayer.Models.ProductModels;
using Shared.DataTransferObjects.ProductModelsDto;

namespace Service.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand,BrandDto>();
            CreateMap<Product,ProductDto>()
                .ForMember(dest => dest.BrandName,options => options.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.TypeName,options => options.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.PictureUrl,options => options.MapFrom<PictureResolver>());
            CreateMap<ProductType,TypeDto>();

        }
    }
}
