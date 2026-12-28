using AutoMapper;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using SatopsApplication.Services.Base;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace SatopsApplication.Services
{
    public class GroundStationService : IGroundStationService
    {
        private readonly GroundStationRepository _repository;
        private readonly IMapper _mapper;

        public GroundStationService(GroundStationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GroundStationResponse> AddGroundStation(AddGroundModel addModel)
        {
            var entity = _mapper.Map<GroundStations>(addModel);

            return _mapper.Map<GroundStationResponse>(await _repository.AddAsync(entity));
        }

        public async Task<IEnumerable<GroundStationResponse>> GetAllStations() => _mapper.Map<IEnumerable<GroundStationResponse>>(await _repository.GetAllStations());

        public async Task<GroundStationResponse> GetStationById(Guid id) => _mapper.Map<GroundStationResponse>(await _repository.GetStationById(id));

        public async Task<GroundStationResponse> UpdateGroundStation(UpdateGroundStationModel updateModel)
        {
            var existingEntity = await GetStationById(updateModel.Id);

            if (existingEntity is null) return null;

            await _repository.UpdateAsync(_mapper.Map<GroundStations>(updateModel));

            return _mapper.Map<GroundStationResponse>(updateModel);
        }

        public async Task<bool> DeleteGroundStation(Guid id) => await _repository.Delete(id);
    }
}