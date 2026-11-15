using Helpers.ModelHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RuleApplication.Models;
using RuleApplication.Services.Base;

namespace RuleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlarmController : ControllerBase
    {
        private readonly IAlarmService _service;

        public AlarmController(IAlarmService service)
        {
            _service = service;
        }

        // RE tarafından ilk ayağa kalkarken kullanılır.
        // Tüm alarmları çekerek sistemde kontrol sağlar.
        [HttpGet("getAllAlarm")]
        public async Task<ActionResult<ApiResponse>> GetAllAlarm()
        {
            var response = await _service.GetAllAlarm();

            return response.Count == 0 ? new ApiResponse(System.Net.HttpStatusCode.NotFound, message: "Alarms not found") :
                new ApiResponse(System.Net.HttpStatusCode.OK, result: response);
        }

        [HttpGet("getAllActiveAlarms")]
        public async Task<ActionResult<ApiResponse>> GetAllActiveAlarms()
        {
            var response = await _service.GetAllActiveAlarms();
            return response == null ? new ApiResponse(System.Net.HttpStatusCode.NotFound, message: "Active Alarm not found") :
                new ApiResponse(System.Net.HttpStatusCode.OK, result: response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> AddAlarm([FromBody] AddAlarmModel addModel)
        {
            var response = await _service.AddAlarm(addModel);
            return response == null ? new ApiResponse(System.Net.HttpStatusCode.BadRequest, message: "Alarm could not be added") :
                new ApiResponse(System.Net.HttpStatusCode.OK, result: response);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse>> UpdateAlarm([FromBody] UpdateAlarmModel updateModel)
        {
            var response = await _service.UpdateAlarm(updateModel);
            return response == null ? new ApiResponse(System.Net.HttpStatusCode.BadRequest, message: "Alarm could not be updated") :
                new ApiResponse(System.Net.HttpStatusCode.OK, result: response);
        }

        [HttpDelete]
        public async Task<ActionResult<ApiResponse>> DeleteAlarm(Guid id)
        {
            var response = await _service.DeleteAlarm(id);
            return response == false ? new ApiResponse(System.Net.HttpStatusCode.BadRequest, message: "Alarm could not be deleted") :
                new ApiResponse(System.Net.HttpStatusCode.OK, result: response);
        }
    }
}