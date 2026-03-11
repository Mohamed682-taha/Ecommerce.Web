using Shared.DataTransferObjects.BasketModelsDto;

namespace DomainLayer.Interfaces
{
    public interface IPaymentService
    {
        Task<CustomerBasketDto> CreateOrUpdatePaymentIntent(string BasketId);
    }
}
