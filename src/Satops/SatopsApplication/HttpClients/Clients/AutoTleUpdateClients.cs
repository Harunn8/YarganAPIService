using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SatopsApplication.HttpClients.Clients.Base;
using SatopsApplication.HttpClients.Settings;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using System.Net;

namespace SatopsApplication.HttpClients.Clients
{
    public class AutoTleUpdateClients : IAutoTleHttpClients
    {
        private readonly HttpClient _client;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private readonly AutoTleHttpClientSettings _settings;
        private readonly CookieContainer _cookieContainer = new();

        public AutoTleUpdateClients(IOptions<AutoTleHttpClientSettings> settings)
        {
            _settings = settings.Value;

            var handler = new HttpClientHandler()
            {
                CookieContainer = _cookieContainer,
                UseCookies = true
            };

            _client = new HttpClient(handler) { BaseAddress = new Uri(_settings.BaseUrl) };
        }

        public async Task<string> GetTleAsync(string[] noradIds)
        {
            var noradIdString = string.Join(",", noradIds);

            var requestUrl = $"{_settings.GetTleDataUrl}{noradIdString}/orderby/NORAD_CAT_ID%20ASC/format/3le";

            var response = await _client.GetAsync(requestUrl);

            if (response?.StatusCode != HttpStatusCode.OK) return string.Empty;

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<bool> LoginAsync(string userName, string password)
        {
            var loginCredentialsModel = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string,string>("identity", userName),
                new KeyValuePair<string, string>("password", password)
            });

            var loginResponse = await _client.PostAsync(_settings.LoginUrl, loginCredentialsModel);

            if (loginResponse?.StatusCode != HttpStatusCode.OK) return false;

            return true;
        }

        public async Task<bool> WhoAmI()
        {
            var response = await _client.GetAsync(_settings.WhoAmIUrl);

            if (response?.StatusCode != HttpStatusCode.OK) return false;

            return JsonConvert.DeserializeObject<WhoAmIResponseModel>(await response.Content.ReadAsStringAsync()).logged_in is false ? false : true;
        }

        //public async Task<TleResponse> GetExistingTle()
        //{
        //    var response = await _client.GetAsync(_settings.GetExistingTleUrl);

        //    if (response?.StatusCode != HttpStatusCode.OK) return null;

        //    return JsonConvert.DeserializeObject<TleResponse>(await response.Content.ReadAsStringAsync());
        //}

        public void Dispose()
        {
            _lock.Dispose();
            _client.Dispose();
        }
    }
}
