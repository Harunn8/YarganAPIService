using Microsoft.AspNetCore.Mvc;
using RuleApplication.Models;
using RuleApplication.Services.Base;

namespace RuleAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AlarmController : ControllerBase
    {
        private readonly IAlarmService _service;

        public AlarmController(IAlarmService service) { _service = service; }

        [HttpGet]
        public async Task<ActionResult> GetAllAlarm()
        {
            var response = await _service.GetAllAlarm();

            return response is null ? NotFound("Alarm not found") : Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult> GetAlarmsWithDeviceId(Guid id)
        {
            var response = await _service.GetAlarmsWithDeviceId(id);

            return response is null ? NotFound("Alarm not found") : Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> AddAlarm([FromBody] AddAlarmModel addAlarmModel)
        {
            var response = await _service.AddAlarm(addAlarmModel);

            return response is null ? UnprocessableEntity("Alarm could not add") : Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateAlarm([FromBody] UpdateAlarmModel updateAlarmModel)
        {
            var response = await _service.UpdateAlarm(updateAlarmModel);

            return response is null ? UnprocessableEntity("Alarm could not update") : Ok(response);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteAlarm(Guid id)
        {
            var response = await _service.DeleteAlarm(id);

            return response is false ? UnprocessableEntity("Alarm could not delete") : Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> SetExecuteAlarm(Guid id)
        {
            var response = await _service.SetExecuteAlarm(id);

            return response is false ? UnprocessableEntity("Alarm could not set ack") : Ok(response);
        }
    }
}