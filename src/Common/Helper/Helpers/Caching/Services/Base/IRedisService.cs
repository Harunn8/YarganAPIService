namespace Helpers.Caching.Services.Base
{
    public interface IRedisService : IDisposable
    {
        Task<string> GetAsync(string key);
        Task<bool> StringSetAsync(string key, string value, int ttlSeconds);
        Task<bool> DeleteAsync(string key);
    }
}