using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using YarganCore.Entities;

namespace SatopsApplication.GhostPass
{
    /// <summary>
    /// Etkin hayalet geçiş oturumunu bellekte tutar ve değişiklikleri canlı yayınlar.
    /// Bilerek veritabanına, MQTT'ye ve Rule API'ye bağlı değildir: hayalet geçiş gerçek cihazlara ulaşamaz.
    /// </summary>
    public class GhostSessionStore
    {
        private static readonly TimeSpan OnlineTimeout = TimeSpan.FromSeconds(15);
        private static readonly TimeSpan ExpireAfterLos = TimeSpan.FromMinutes(2);

        private readonly Lock _lock = new();
        private readonly ConcurrentDictionary<Guid, Channel<GhostEvent>> _subscribers = new();
        private GhostSession? _session;
        private DateTime _lastSeenUtc;

        public GhostSession? Current
        {
            get { lock (_lock) return _session; }
        }

        public static bool IsActive(GhostSession? session) => session?.Phase is GhostPhase.Planned or GhostPhase.Running;

        /// <summary>Etkin oturum yoksa yenisini başlatır; varsa false döner.</summary>
        public bool TryStart(GhostSession session)
        {
            lock (_lock)
            {
                if (IsActive(_session)) return false;

                _session = session with { SimulatorOnline = true };
                _lastSeenUtc = DateTime.UtcNow;
                Publish("triggered", _session);
                Publish("session", _session);
                return true;
            }
        }

        public GhostSession? Cancel(Guid sessionId)
        {
            lock (_lock)
            {
                if (_session?.Id != sessionId) return null;
                if (IsActive(_session)) End(GhostPhase.Cancelled, PassStatus.Canceled, "Hayalet geçiş iptal edildi");
                return _session;
            }
        }

        /// <summary>Raporu işler. Oturum artık etkin değilse null döner; simülatör bunu görünce durur.</summary>
        public GhostSession? Report(Guid sessionId, GhostReportModel report)
        {
            lock (_lock)
            {
                if (_session?.Id != sessionId || !IsActive(_session)) return null;

                _lastSeenUtc = DateTime.UtcNow;
                var changed = !_session.SimulatorOnline;
                _session = _session with { SimulatorOnline = true };

                var pass = _session.Passes.FirstOrDefault(x => x.Id == report.PassId);

                if (pass != null)
                {
                    foreach (var c in report.Commands)
                        Publish("command", new GhostCommandEvent(sessionId, pass.Id, c.AtUtc, c.Device, c.Command, c.Response, c.Description, c.Success));

                    if (report.Telemetry is { } t)
                        Publish("telemetry", new GhostTelemetryEvent(sessionId, pass.Id, t.AtUtc, t.Azimuth, t.Elevation, t.SspaOn, t.SspaPowerDbm, t.ModemLocked, t.SnrDb));

                    if (report.Status is { } status && CanMove(pass.Status, status))
                    {
                        var passes = _session.Passes.Select(x => x.Id == pass.Id ? x with { Status = status, Note = report.Note ?? x.Note } : x).ToList();
                        var finished = passes.All(x => x.Status is not (PassStatus.Queued or PassStatus.Tracking));
                        var phase = !finished ? GhostPhase.Running
                            : passes.Any(x => x.Status == PassStatus.Failed) ? GhostPhase.Failed
                            : GhostPhase.Completed;

                        _session = _session with { Passes = passes, Phase = phase };
                        changed = true;
                    }
                }

                if (changed) Publish("session", _session);

                return _session;
            }
        }

        /// <summary>Simülatör kapanırsa bunu yayınlar; son LOS geçtiyse oturumu kapatır ki yeni tetik alınabilsin.</summary>
        public void CheckLiveness(DateTime nowUtc)
        {
            lock (_lock)
            {
                if (!IsActive(_session)) return;

                var online = nowUtc - _lastSeenUtc <= OnlineTimeout;
                var lastLos = _session!.Passes.Where(x => x.Status is PassStatus.Queued or PassStatus.Tracking).Max(x => x.LosUtc);

                if (!online && nowUtc > lastLos + ExpireAfterLos)
                {
                    End(GhostPhase.Failed, PassStatus.Failed, "Simülatör bağlantısı koptu");
                    return;
                }

                if (online == _session.SimulatorOnline) return;

                _session = _session with { SimulatorOnline = online };
                Publish("session", _session);
            }
        }

        /// <summary>Olay akışı. İlk olay her zaman güncel oturumdur (yoksa null).</summary>
        public async IAsyncEnumerable<GhostEvent> Subscribe([EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var id = Guid.NewGuid();
            var channel = Channel.CreateBounded<GhostEvent>(new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.DropOldest });

            lock (_lock)
            {
                _subscribers[id] = channel;
                channel.Writer.TryWrite(new GhostEvent("session", _session));
            }

            try
            {
                await foreach (var item in channel.Reader.ReadAllAsync(cancellationToken)) yield return item;
            }
            finally
            {
                _subscribers.TryRemove(id, out _);
            }
        }

        private static bool CanMove(PassStatus from, PassStatus to) => (from, to) switch
        {
            (PassStatus.Queued, PassStatus.Tracking or PassStatus.Failed) => true,
            (PassStatus.Tracking, PassStatus.Completed or PassStatus.Failed) => true,
            _ => false
        };

        private void End(GhostPhase phase, PassStatus status, string note)
        {
            _session = _session! with
            {
                Phase = phase,
                Passes = _session.Passes.Select(x => x.Status is PassStatus.Queued or PassStatus.Tracking ? x with { Status = status, Note = note } : x).ToList()
            };

            Publish("session", _session);
        }

        private void Publish(string type, object? data)
        {
            foreach (var channel in _subscribers.Values) channel.Writer.TryWrite(new GhostEvent(type, data));
        }
    }
}
