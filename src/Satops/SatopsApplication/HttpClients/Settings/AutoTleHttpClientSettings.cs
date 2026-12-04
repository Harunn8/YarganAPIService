using MQTTnet;

namespace SatopsApplication.HttpClients.Settings
{
    public class AutoTleHttpClientSettings
    {
        public string BaseUrl { get; set; }
        public string WhoAmIUrl { get; set; }
        public string LoginUrl { get; set; }
        public string GetTleDataUrl { get; set; }
        public string GetExistingTleUrl {  get; set; }
    }
}