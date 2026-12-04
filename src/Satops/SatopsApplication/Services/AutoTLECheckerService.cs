using Microsoft.Extensions.Hosting;
using SatopsApplication.Responses;
using System.Net;
using System.Net.Http.Json;

namespace SatopsApplication.Services
{
    public class AutoTLECheckerService : BackgroundService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AutoTLECheckerService(IHttpClientFactory httpClientFactory) { _httpClientFactory = httpClientFactory; }

        public event Action<CancellationToken>? OnUpdate;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            TimeSpan delay = TimeSpan.FromSeconds(6);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!await HasInternet("www.space-track.org", stoppingToken)) Console.WriteLine("No internet connection, skipping this cycle.");

                    else OnUpdate.Invoke(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }

                catch (InvalidOperationException opEx) { Console.WriteLine($"ERROR!!! InvalidOperationException: {opEx.Message}"); }

                try { await Task.Delay(delay, stoppingToken); }

                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            }
        }

        public async Task<bool> HasInternet(string host, CancellationToken ct)
        {
            try
            {
                var address = await Dns.GetHostAddressesAsync(host, ct);

                return address.Length > 0;
            }
            catch (Exception ex) { return false; }
        }
    }
}