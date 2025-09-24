using System.Threading.Tasks;

namespace Platform.Caching.Shared
{
    /// <summary>
    /// Provide caching implementations for application data: e.g. in-memory, distributed, or redis etc
    /// </summary>
    public interface IAppCache
    {
        void Add(string cacheKey, object cachedData, double expiryMinutes);

        T GetValue<T>(string cacheKey);
    }
}
