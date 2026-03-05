using DomainLayer.Interfaces;
using DomainLayer.Models.BasketModels;
using StackExchange.Redis;
using System.Text.Json;

namespace Persistence.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket,TimeSpan? TimeToLive = null)
        {
            var serializedBasket = JsonSerializer.Serialize(basket);
            var isCreatedOrUpdated = await _database.StringSetAsync(basket.Id,serializedBasket,TimeToLive ?? TimeSpan.FromDays(30));
            if ( isCreatedOrUpdated )
                return await GetBasketAsync(basket.Id);
            else
                return null;
        }

        public async Task<bool> DeleteBaseketAsync(string Id) => await _database.KeyDeleteAsync(Id);

        public async Task<CustomerBasket?> GetBasketAsync(string Id)
        {
            var basket = await _database.StringGetAsync(Id);
            if ( basket.IsNullOrEmpty )
                return null;
            return JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
    }
}
