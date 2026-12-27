using SatopsApplication.GhostPass;
using SatopsApplication.Services.Base;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace SatopsApplication.Services
{
    /// <summary>Geçişleri yalnızca okur. MQTT ve Rule API bağımlılığı bilerek yoktur.</summary>
    public class GhostPassService : IGhostPassService
    {
        public const int MaxPasses = 50;

        private static readonly TimeZoneInfo TurkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");

        private readonly SatellitePassesRepository _repository;
        private readonly ITleService _tleService;
        private readonly GhostSessionStore _store;

        public GhostPassService(SatellitePassesRepository repository, ITleService tleService, GhostSessionStore store)
        {
            _repository = repository;
            _tleService = tleService;
            _store = store;
        }

        public async Task<List<GhostCandidateResponse>> GetCandidates()
        {
            var tracked = await _repository.GetQueryable(x => x.Status == PassStatus.SelectTracking || x.Status == PassStatus.Queued);

            var candidates = tracked.Select(x => new GhostCandidateResponse
            {
                Name = x.Name,
                Source = "tracked",
                AosUtc = ToUtc(x.AOS),
                LosUtc = ToUtc(x.LOS),
                MaxElevation = x.MaxElevation,
                IsImportant = x.IsImportent
            }).ToList();

            var computed = await _tleService.GetSchedules() ?? [];

            foreach (var pass in computed)
            {
                var aos = ToUtc(pass.AOS);

                // Takibe alınmış geçiş, hesaplanan listede ikinci kez gösterilmez.
                if (candidates.Any(x => x.Source == "tracked" && x.Name == pass.Name && Math.Abs((x.AosUtc - aos).TotalSeconds) < 30)) continue;

                candidates.Add(new GhostCandidateResponse
                {
                    Name = pass.Name,
                    Source = "tle",
                    AosUtc = aos,
                    LosUtc = ToUtc(pass.LOS),
                    MaxElevation = pass.MaximumElevation
                });
            }

            return candidates.OrderBy(x => x.AosUtc).ToList();
        }

        public async Task<(GhostSession? Session, string? Error)> Trigger(GhostTriggerModel model)
        {
            var now = DateTime.UtcNow;

            foreach (var pass in model.Passes)
            {
                pass.AosUtc = AsUtc(pass.AosUtc);
                pass.LosUtc = AsUtc(pass.LosUtc);
            }

            if (Validate(model, now) is { } error) return (null, error);

            var tle = await _tleService.GetTle();
            var setupSeconds = Math.Max(tle?.SetupInterval ?? 0, 0);

            var session = new GhostSession
            {
                Id = Guid.NewGuid(),
                Phase = GhostPhase.Planned,
                TriggeredAtUtc = now,
                SetupSeconds = setupSeconds,
                Speed = model.Speed,
                RealTime = model.StartInSeconds is null,
                Passes = GhostPassPlanner.Plan(model, setupSeconds, now).Select(x => GhostTrackCalculator.WithTrack(x, tle)).ToList()
            };

            return _store.TryStart(session) ? (_store.Current, null) : (null, null);
        }

        private static string? Validate(GhostTriggerModel model, DateTime nowUtc)
        {
            if (model.Passes.Count == 0) return "En az bir geçiş seçilmeli.";
            if (model.Passes.Count > MaxPasses) return $"En fazla {MaxPasses} geçiş seçilebilir.";
            if (model.Passes.Any(x => string.IsNullOrWhiteSpace(x.Name) || x.LosUtc <= x.AosUtc)) return "Geçiş adı boş olamaz ve LOS, AOS'tan sonra olmalı.";
            if (!(model.Speed >= 1 && model.Speed <= 60)) return "Hız 1 ile 60 arasında olmalı.";
            if (model.StartInSeconds is < 5 or > 3600) return "İlk AOS 5 ile 3600 saniye sonrasına alınabilir.";

            if (model.StartInSeconds is null)
            {
                if (model.Speed != 1) return "Gerçek AOS beklenirken hız 1 olmalı.";
                if (model.Passes.Any(x => x.AosUtc <= nowUtc)) return "Gerçek AOS modunda yalnızca gelecekteki geçişler seçilebilir.";
            }

            return null;
        }

        private static DateTime AsUtc(DateTime value) => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        // Veritabanı ve TleService Türkiye saatini saat dilimi bilgisi olmadan tutar.
        private static DateTime ToUtc(DateTime turkeyTime) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(turkeyTime, DateTimeKind.Unspecified), TurkeyTimeZone);
    }
}
