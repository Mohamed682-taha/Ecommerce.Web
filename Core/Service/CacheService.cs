using ServiceAbstraction;
using StackExchange.Redis;
using System.Text.Json;

namespace Service
{
    public class CacheService(IConnectionMultiplexer connection) : ICacheService
    {
        private readonly IDatabase _database = connection.GetDatabase();

        public async Task CacheDataAsync(string CacheKey,object Response,TimeSpan ExpireTime)
        {
            var options = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var serializedResponse = JsonSerializer.Serialize(Response,options);
            await _database.StringSetAsync(CacheKey,serializedResponse,ExpireTime);
        }

        public async Task<string?> GetCachedDataAsync(string CacheKey)
        {
            var cachedRespone = await _database.StringGetAsync(CacheKey);
            if ( cachedRespone.IsNullOrEmpty )
                return null;
            return cachedRespone;

        }
    }
}
