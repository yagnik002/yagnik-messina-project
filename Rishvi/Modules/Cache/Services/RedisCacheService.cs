using Microsoft.Extensions.Caching.Distributed;

namespace Rishvi.Modules.Cache.Services;

public class RedisCacheService(IDistributedCache cache) : ICacheService
{
    public async Task<T?> GetAsync<T>(string key)
    {
        var data = await cache.GetStringAsync(key);
        if (data == null)
        {
            return default;
        }
        return System.Text.Json.JsonSerializer.Deserialize<T>(data);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(60)
        };
        
        var data = System.Text.Json.JsonSerializer.Serialize(value);
        await cache.SetStringAsync(key, data, options);
    }

    public async Task RemoveAsync(string key)
    {
        await cache.RemoveAsync(key);
    }
}
