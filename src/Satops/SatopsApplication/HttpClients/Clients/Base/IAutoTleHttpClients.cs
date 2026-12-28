using SatopsApplication.Responses;

namespace SatopsApplication.HttpClients.Clients.Base
{
    public interface IAutoTleHttpClients : IDisposable
    {
        public Task<bool> WhoAmI();
        public Task<bool> LoginAsync(string userName, string password);
        public Task<string> GetTleAsync(string[] noradIds);
        //public Task<TleResponse> GetExistingTle();
    }
}