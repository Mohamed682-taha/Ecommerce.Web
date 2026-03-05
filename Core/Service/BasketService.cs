using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Interfaces;
using DomainLayer.Models.BasketModels;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModelsDto;

namespace Service
{
    public class BasketService(IBasketRepository _basketRepository,IMapper _mapper) : IBasketService
    {
        public async Task<CustomerBasketDto> CreateOrUpdateBasketAsync(CustomerBasketDto basketDto)
        {
            var customerBasket = _mapper.Map<CustomerBasketDto,CustomerBasket>(basketDto);
            var CreatedOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket);
            if ( CreatedOrUpdatedBasket is not null )
                return await GetBasketAsync(basketDto.Id);
            else
                throw new Exception("Can not create or update Basket now , try again later");
        }

        public async Task<bool> DeleteBasketAsync(string Id) => await _basketRepository.DeleteBaseketAsync(Id);

        public async Task<CustomerBasketDto> GetBasketAsync(string Id)
        {
            var basket = await _basketRepository.GetBasketAsync(Id);
            if ( basket is not null )
                return _mapper.Map<CustomerBasket,CustomerBasketDto>(basket);
            else
                throw new BasketNotFoundException(Id);
        }
    }
}
