using Microsoft.AspNetCore.Mvc;
using SatopsApplication.Models;
using SatopsApplication.Services.Base;

namespace SatopsAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AutoTleController : ControllerBase
    {
        private readonly IAutoTleService _service;

        public AutoTleController(IAutoTleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetTleConfiguration() 
            =>  Ok(await _service.GetAutoTleConfigurations());

        //[HttpGet]
        //public async Task<ActionResult> GetActiveTLEs()
        //    => Ok(await _service.GetActiveTleByNoradIds());

        [HttpPost]
        public async Task<ActionResult> AddAsync([FromBody] AddAutoTleInformationModel model)
            => Ok(await _service.AddAutoTleConfiguration(model));

        [HttpPut]
        public async Task<ActionResult> UpdateAsync([FromBody] UpdateAutoTleModel updateModel)
            => Ok(await _service.UpdateAutoTleConfiguration(updateModel));

        [HttpDelete]
        public async Task<ActionResult> DeleteConfiguration(Guid id)
            => Ok(await _service.DeleteAutoTleConfiguration(id));
    }
}