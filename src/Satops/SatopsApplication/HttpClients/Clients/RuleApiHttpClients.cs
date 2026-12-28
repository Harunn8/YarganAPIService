using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RuleApplication.Models;
using RuleApplication.Responses;
using SatopsApplication.HttpClients.Clients.Base;
using SatopsApplication.HttpClients.Settings;
using SatopsApplication.Responses;
using System.Net.Http.Json;

namespace SatopsApplication.HttpClients.Clients
{
    public class RuleApiHttpClients : IRuleApiHttpClients
    {
        private readonly HttpClient _client;
        private readonly HttpClientSettings _settings;

        public RuleApiHttpClients(IHttpClientFactory _clientFactory, IOptions<HttpClientSettings> settings)
        {
            _client = _clientFactory.CreateClient();

            _settings = settings.Value;
        }

        public async Task<CronPolicyResponse> AddCronPolicy(AddCronPolicyModel addModel)
        {
            var response = await _client.PostAsJsonAsync(_settings.AddCronPolicyUrl, addModel);

            if (response?.StatusCode != System.Net.HttpStatusCode.OK) return null;

            var cronPolicyResponse = JsonConvert.DeserializeObject<CronPolicyResponse>(await response.Content.ReadAsStringAsync());

            return cronPolicyResponse;
        }

        public async Task<PolicyScriptResponse> AddPolicyScript(AddScriptModel addModel)
        {
            var response = await _client.PostAsJsonAsync(_settings.AddPolicyScriptUrl, addModel);

            if (response?.StatusCode != System.Net.HttpStatusCode.OK) return null;

            var policyScriptResponse = JsonConvert.DeserializeObject<PolicyScriptResponse>(await response.Content.ReadAsStringAsync());

            return policyScriptResponse;
        }

        public async Task<bool> DeleteCronPolicy(Guid id)
        {
            var response = await _client.DeleteAsync($"{_settings.DeleteCronPolicyUrl}/{id}");

            if (response?.StatusCode != System.Net.HttpStatusCode.OK) return false;

            return true;
        }

        public async Task<bool> DeletePolicyScript(Guid id)
        {
            var response = await _client.DeleteAsync($"{_settings.DeletePolicyScriptUrl}/{id}");

            if (response?.StatusCode != System.Net.HttpStatusCode.OK) return false;

            return true;
        }

        public async Task<PolicyScriptResponse> GetPolicyScript(Guid id)
        {
            var response = await _client.GetAsync($"{_settings.GetPolicyScriptUrl}/{id}?=");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;

            // Diğer hatalar script'in olmadığı anlamına gelmez, durum koduyla bildirilir.
            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<PolicyScriptResponse>(await response.Content.ReadAsStringAsync());
        }

        public async Task<bool> StartCronPolicy(Guid id, bool status = true)
        {
            var startModel = new CronJobStatusModel { Id = id, Status = status };

            var response = await _client.PutAsJsonAsync($"{_settings.StartCronPolicyScriptUrl}/{id},{status}", startModel);

            if (response?.StatusCode != System.Net.HttpStatusCode.OK) return false;

            return JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());
        }
    }
}