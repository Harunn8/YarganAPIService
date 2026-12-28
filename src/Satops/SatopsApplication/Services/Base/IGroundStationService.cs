using SatopsApplication.Models;
using SatopsApplication.Responses;

namespace SatopsApplication.Services.Base
{
    public interface IGroundStationService
    {
        Task<IEnumerable<GroundStationResponse>> GetAllStations();
        Task<GroundStationResponse> GetStationById(Guid id);
        Task<GroundStationResponse> AddGroundStation(AddGroundModel addModel);
        Task<GroundStationResponse> UpdateGroundStation(UpdateGroundStationModel updateModel);
        Task<bool> DeleteGroundStation(Guid id);
    }
}