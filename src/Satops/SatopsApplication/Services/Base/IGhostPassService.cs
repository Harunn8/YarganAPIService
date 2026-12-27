using SatopsApplication.GhostPass;

namespace SatopsApplication.Services.Base
{
    public interface IGhostPassService
    {
        Task<List<GhostCandidateResponse>> GetCandidates();
        Task<(GhostSession? Session, string? Error)> Trigger(GhostTriggerModel model);
    }
}
