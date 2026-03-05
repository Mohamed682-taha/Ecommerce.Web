using DomainLayer.Models.BasketModels;

namespace DomainLayer.Interfaces
{
    public interface IBasketRepository
    {
        Task<bool> DeleteBaseketAsync(string Id);
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket,TimeSpan? TimeToLive = null);
        Task<CustomerBasket?> GetBasketAsync(string Id);
    }
}
