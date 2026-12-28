using Microsoft.AspNetCore.Mvc;
using SatopsApplication.Models;
using SatopsApplication.Services.Base;

namespace SatopsAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GroundStationController : ControllerBase
    {
        private readonly IGroundStationService _service;

        public GroundStationController(IGroundStationService service) { _service = service; }

        [HttpGet]
        public async Task<ActionResult> GetAllGroundStation()
        {
            var response = await _service.GetAllStations();

            return response.Count() is 0 ? NotFound("Ground stations not found") : Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult> GetGroundStationById(Guid id)
        {
            var response = await _service.GetStationById(id);

            return response is null ? NotFound("Ground stations not found") : Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> AddGroundStation([FromBody] AddGroundModel addModel)
        {
            var response = await _service.AddGroundStation(addModel);

            return response is null ? UnprocessableEntity("Ground station could not add") : Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateGroundStation([FromBody] UpdateGroundStationModel updateModel)
        {
            var response = await _service.UpdateGroundStation(updateModel);

            return response is null ? UnprocessableEntity("Ground station could not update") : Ok(response);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteGroundStation(Guid id) => Ok(await _service.DeleteGroundStation(id));
    }
}