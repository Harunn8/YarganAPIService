using SatopsApplication.Models;
using SatopsApplication.Responses;

namespace SatopsApplication.Services.Base
{
    public interface IAutoTleService
    {
        Task<AutoTleAddResponse> AddAutoTleConfiguration(AddAutoTleInformationModel addModel);
        Task<AutoTleGeneralResponse> GetAutoTleConfigurations();
        Task<AutoTleGeneralResponse> UpdateAutoTleConfiguration(UpdateAutoTleModel updateModel);
        Task<bool> DeleteAutoTleConfiguration(Guid id);
        //Task<List<ActiveTleResponses>> GetActiveTleByNoradIds();
    }
}