using DomainLayer.Models.BasketModels;

namespace DomainLayer.Interfaces
{
    public interface IPaymentService
    {
        Task<CustomerBasket> CreateOrUpdatePaymentIntent(string BasketId);
    }
}
