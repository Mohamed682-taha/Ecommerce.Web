namespace ServiceAbstraction
{
    public interface ICacheService
    {
        Task CacheDataAsync(string CacheKey,object Response,TimeSpan ExpireTime);
        Task<string?> GetCachedData(string CacheKey);
    }
}
