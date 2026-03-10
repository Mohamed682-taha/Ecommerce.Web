using AutoMapper;
using DomainLayer.Models.OrderModels;
using Shared.DataTransferObjects.OrderModelsDto;

namespace Service.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order,OrderDto>().ForMember(dest => dest.Status,options => options.MapFrom(src => src.Status));
            CreateMap<OrderItem,OrderItemDto>();
            CreateMap<DeliveryMethod,DeliveryMethodDto>();
            CreateMap<AddressOrderDto,Address>().ReverseMap();
        }
    }
}
