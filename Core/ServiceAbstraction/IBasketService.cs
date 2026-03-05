using Shared.DataTransferObjects.BasketModelsDto;

namespace ServiceAbstraction
{
    public interface IBasketService
    {
        Task<bool> DeleteBasketAsync(string Id);
        Task<CustomerBasketDto> CreateOrUpdateBasketAsync(CustomerBasketDto basketDto);
        Task<CustomerBasketDto> GetBasketAsync(string Id);
    }
}
