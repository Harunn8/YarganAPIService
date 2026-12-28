using Microsoft.AspNetCore.Mvc;
using SatopsApplication.Exceptions;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using SatopsApplication.Services.Base;
using System.Diagnostics;

namespace SatopsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SatellitePassController : ControllerBase
    {
        private readonly ISatellitePassService _service;

        public SatellitePassController(ISatellitePassService service)
        {
            _service = service;
        }

        [HttpGet("getallpasses")]
        public async Task<ActionResult> GetAllPasses()
        {
            var response = await _service.GetAllPasses();

            return response.Count == 0 ? NotFound("Could not pass find") : Ok(response);
        }

        [HttpGet("getpassbyid/{id}")]
        public async Task<ActionResult> GetPassById(Guid id)
        {
            var response = await _service.GetPassById(id);

            return response == null ? NotFound("Pass could not find") : Ok(response);
        }

        [HttpPost("addpass")]
        public async Task<ActionResult> AddPass([FromBody] AddSatelliteModel addModel)
        {
            var response = await _service.AddPass(addModel);

            return response == null ? BadRequest("Pass could not add") : Ok(response);
        }

        [HttpPost("getpassbyrange")]
        public async Task<ActionResult> AddPassesByRange([FromBody] List<AddSatelliteModel> addModels)
        {
            var response = await _service.AddPasses(addModels);

            return response.Count == 0 ? BadRequest("Passes could not add") : Ok(response);
        }

        [HttpPut("autostartorstop")]
        public async Task<ActionResult> AutoStartOrStop(bool status)
        {
            try
            {
                var response = await _service.AutoStartOrStop(status);

                return response == false ? BadRequest(response) : Ok(response);
            }
            catch (DefaultScriptNotFoundException ex)
            {
                return UnprocessableEntity(ex.Message);
            }
        }

        [HttpPost("addpassesfromtle")]
        public async Task<ActionResult> AddPassesFromTle([FromBody] List<AddPassesScheduleModel> satellitePassResponseFromTles)
        {
            var response = await _service.AddPassesFromTle(satellitePassResponseFromTles);

            return response.Count == 0 ? NotFound("Passes not found") : Ok(response);
        }

        [HttpGet("getschedulesbystation")]
        public async Task<ActionResult> GetSchedulesByStationId([FromQuery]Guid stationId)
        {
            Stopwatch st = new();

            st.Start();

            var response = await _service.GetSchedules(stationId);

            st.Stop();

            Console.WriteLine($"Single station calcute passes time : {st.Elapsed}");
            
            return !response.Any() ? NotFound("Passes not found") : Ok(response);

            
        }

        [HttpPost("getschedulesbystations")]
        public async Task<ActionResult> GetSchedulesByStationIds([FromBody]List<Guid> stationIds)
        {
            Stopwatch st = new();

            st.Start();

            var response = await _service.GetSchedulesByGroundStations(stationIds);

            st.Stop();

            Console.WriteLine($"Multiple station calcute passes time : {st.Elapsed}");

            return !response.Any() ? NotFound("Passes not found") : Ok(response);
        }
    }
}