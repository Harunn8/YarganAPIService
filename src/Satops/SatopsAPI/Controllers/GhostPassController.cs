using Microsoft.AspNetCore.Mvc;
using SatopsApplication.GhostPass;
using SatopsApplication.Services.Base;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;

namespace SatopsAPI.Controllers
{
    /// <summary>Simülatörün hayalet geçişleri. Gerçek planlayıcıya ve cihazlara dokunmaz.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class GhostPassController : ControllerBase
    {
        private readonly IGhostPassService _service;
        private readonly GhostSessionStore _store;

        public GhostPassController(IGhostPassService service, GhostSessionStore store)
        {
            _service = service;
            _store = store;
        }

        [HttpGet("candidates")]
        public async Task<ActionResult<List<GhostCandidateResponse>>> GetCandidates() => Ok(await _service.GetCandidates());

        [HttpGet("active")]
        public ActionResult<GhostSession> GetActive() => _store.Current is { } session && GhostSessionStore.IsActive(session) ? Ok(session) : NoContent();

        [HttpPost("trigger")]
        public async Task<ActionResult<GhostSession>> Trigger([FromBody] GhostTriggerModel model)
        {
            var (session, error) = await _service.Trigger(model);

            if (error != null) return BadRequest(error);

            return session == null ? Conflict("Zaten etkin bir hayalet geçiş var. Önce onu iptal edin.") : Ok(session);
        }

        [HttpPost("{sessionId:guid}/report")]
        public ActionResult<GhostSession> Report(Guid sessionId, [FromBody] GhostReportModel report)
        {
            var session = _store.Report(sessionId, report);

            return session == null ? Conflict("Hayalet geçiş artık etkin değil.") : NoContent();
        }

        [HttpPost("{sessionId:guid}/cancel")]
        public ActionResult<GhostSession> Cancel(Guid sessionId)
        {
            var session = _store.Cancel(sessionId);

            return session == null ? NotFound("Hayalet geçiş bulunamadı.") : Ok(session);
        }

        [HttpGet("events")]
        public IResult Events(CancellationToken cancellationToken)
        {
            // nginx'in akışı biriktirmesini önler.
            Response.Headers["X-Accel-Buffering"] = "no";

            return TypedResults.ServerSentEvents(Stream(cancellationToken));
        }

        private async IAsyncEnumerable<SseItem<object?>> Stream([EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await foreach (var item in _store.Subscribe(cancellationToken)) yield return new SseItem<object?>(item.Data, item.Type);
        }
    }
}
