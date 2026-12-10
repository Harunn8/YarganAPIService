using Helpers.Caching.Services.Base;
using Helpers.Caching.Settings;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Helpers.Caching.Services
{
    public class RedisService : IRedisService
    {
        private readonly ConnectionMultiplexer _mux;
        private readonly IDatabase _db;
        private readonly RedisSettings _settings;

        public RedisService(IOptions<RedisSettings> settings)
        {
            _settings = settings.Value;

            var configuration = new ConfigurationOptions
            {
                EndPoints = { { _settings.Host, _settings.Port } },
                AbortOnConnectFail = false
            };

            _mux = ConnectionMultiplexer.Connect(configuration);

            _db = _mux.GetDatabase();
        }

        public async Task<string> GetAsync(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;

            var cachedResponse = await _db.StringGetAsync(key);

            if (cachedResponse == RedisValue.Null) return "-1";

            return Convert.ToString(cachedResponse);
        }

        public async Task<bool> StringSetAsync(string key, string value, int ttlSeconds)
        {
            if (!string.Equals("-1", await GetAsync(key))) return false;

            try { return await _db.StringSetAsync(key, value, TimeSpan.FromSeconds(ttlSeconds)); }
            
            catch(Exception ex) { return false; }
        }

        public async Task<bool> DeleteAsync(string key)
        {
            if (!string.Equals("-1", await GetAsync(key))) return true;

            try { return await _db.StringDeleteAsync(key, When.Exists); }

            catch(Exception ex) { return false; }
        }

        public void Dispose()
        {
            _mux.Close();
            
            _mux.Dispose();
        }
    }
}