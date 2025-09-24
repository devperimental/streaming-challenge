using Microsoft.Extensions.Caching.Memory;
using Platform.Caching.Shared;
using System;
using System.Text.Json;

namespace Platform.Caching.InMemory
{
    public class InMemoryCache : IAppCache
    {
        private readonly IMemoryCache _memoryCache;

        public InMemoryCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void Add(string cacheKey, object cachedData, double expiryMinutes)
        {
            var data = JsonSerializer.Serialize(cachedData);
            // Set cache options
            var cacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(expiryMinutes),
                SlidingExpiration = TimeSpan.FromMinutes(expiryMinutes)
            };

            // Store data in cache
            _memoryCache.Set(cacheKey, data, cacheEntryOptions);
        }

    
        public T GetValue<T>(string cacheKey)
        {
            var cacheResponse = default(T);            
            // Try to get data from cache
            if (_memoryCache.TryGetValue(cacheKey, out string? data))
            {
                // Data not in cache, so fetch it (e.g., from database)
                cacheResponse = !string.IsNullOrEmpty(data) ? JsonSerializer.Deserialize<T>(data) : default!;
            }

            return cacheResponse!;
        }
    }
}
