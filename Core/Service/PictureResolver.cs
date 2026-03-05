using AutoMapper;
using DomainLayer.Models.ProductModels;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObjects.ProductModelsDto;

namespace Service
{
    public class PictureResolver(IConfiguration _configuration) : IValueResolver<Product,ProductDto,string>
    {
        public string Resolve(Product source,ProductDto destination,string destMember,ResolutionContext context)
        {
            var url = $"{_configuration.GetSection("Urls")["BaseUrl"]}/{source.PictureUrl}";
            return url;
        }
    }
}
