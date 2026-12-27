using YarganCore.Entities;

namespace SatopsApplication.GhostPass
{
    /// <summary>
    /// Hayalet geçişleri planlar. Çakışma kuralı gerçek planlayıcıyla (SatellitePassService.AutoStartOrStop) aynıdır:
    /// önemli geçiş kalır, önceki geçiş önemli değilse sonraki geçiş kalır.
    /// </summary>
    public static class GhostPassPlanner
    {
        public static List<GhostPassItem> Plan(GhostTriggerModel trigger, int setupSeconds, DateTime nowUtc)
        {
            var ordered = trigger.Passes.OrderBy(x => x.AosUtc).ToList();
            var skipped = new Dictionary<GhostTriggerPassModel, string>();
            GhostTriggerPassModel? kept = null;

            foreach (var pass in ordered)
            {
                if (kept is null || kept.LosUtc.AddSeconds(setupSeconds) <= pass.AosUtc)
                {
                    kept = pass;
                    continue;
                }

                var loser = kept.IsImportant ? pass : kept;
                var winner = kept.IsImportant ? kept : pass;
                skipped[loser] = $"{winner.Name} geçişiyle çakıştığı için atlandı";
                kept = winner;
            }

            var result = new List<GhostPassItem>();
            // Test modunda geçişler arasındaki saatler beklenmez, yalnızca hazırlık süresi bırakılır.
            var cursor = trigger.StartInSeconds is int start ? nowUtc.AddSeconds(start) : (DateTime?)null;

            foreach (var pass in ordered)
            {
                var isSkipped = skipped.TryGetValue(pass, out var note);
                var aos = pass.AosUtc;
                var los = pass.LosUtc;

                if (cursor is DateTime simulatedAos && !isSkipped)
                {
                    aos = simulatedAos;
                    los = aos + (pass.LosUtc - pass.AosUtc) / trigger.Speed;
                    cursor = los.AddSeconds(setupSeconds / trigger.Speed + 2);
                }

                result.Add(new GhostPassItem
                {
                    Id = Guid.NewGuid(),
                    Name = pass.Name,
                    MaxElevation = pass.MaxElevation,
                    IsImportant = pass.IsImportant,
                    OriginalAosUtc = pass.AosUtc,
                    OriginalLosUtc = pass.LosUtc,
                    SetupAtUtc = aos.AddSeconds(-setupSeconds / trigger.Speed),
                    AosUtc = aos,
                    LosUtc = los,
                    Status = isSkipped ? PassStatus.Skipped : PassStatus.Queued,
                    Note = note
                });
            }

            return result;
        }
    }
}
