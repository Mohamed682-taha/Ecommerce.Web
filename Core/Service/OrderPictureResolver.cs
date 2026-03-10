using AutoMapper;
using DomainLayer.Models.OrderModels;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObjects.OrderModelsDto;

namespace Service
{
    public class OrderPictureResolver(IConfiguration _configuration) : IValueResolver<OrderItem,OrderItemDto,string>
    {
        public string Resolve(OrderItem source,OrderItemDto destination,string destMember,ResolutionContext context)
        {
            var url = $"{_configuration["Urls:BaseUrl"]}/{source.PictureUrl}";
            return url;
        }
    }
}
