using Shared.DataTransferObjects.BasketModelsDto;
using Shared.DataTransferObjects.OrderModelsDto;

namespace DomainLayer.Interfaces
{
    public interface IPaymentService
    {
        Task<CustomerBasketDto> CreateOrUpdatePaymentIntent(string BasketId);
        Task<OrderDto> UpdatePaymentIntentToSucceddOrFailed(string PaymentIntentId,bool flag);
    }
}
