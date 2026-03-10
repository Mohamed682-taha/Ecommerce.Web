using AutoMapper;
using DomainLayer.Models.OrderModels;
using Shared.DataTransferObjects.OrderModelsDto;

namespace Service.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order,OrderDto>()
                .ForMember(dest => dest.DeliveryMethod,options => options.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForMember(dest => dest.DeliveryMethodCost,options => options.MapFrom(src => src.DeliveryMethod.Cost));
            CreateMap<OrderItem,OrderItemDto>()
                .ForMember(dest => dest.PictureUrl,options => options.MapFrom<OrderPictureResolver>());
            CreateMap<DeliveryMethod,DeliveryMethodDto>();
            CreateMap<AddressOrderDto,Address>().ReverseMap();
        }
    }
}
