using Microsoft.Extensions.Hosting;

namespace SatopsApplication.GhostPass
{
    public class GhostSessionMonitor : BackgroundService
    {
        private readonly GhostSessionStore _store;

        public GhostSessionMonitor(GhostSessionStore store)
        {
            _store = store;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));

            while (await timer.WaitForNextTickAsync(stoppingToken)) _store.CheckLiveness(DateTime.UtcNow);
        }
    }
}
