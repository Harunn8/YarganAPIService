using AutoMapper;
using SatopsApplication.HttpClients.Clients.Base;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using SatopsApplication.Services.Base;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace SatopsApplication.Services
{
    public class AutoTleService : IAutoTleService
    {
        private readonly IMapper _mapper;
        private readonly IAutoTleHttpClients _httpClient;
        private readonly AutoTleRepository _repository;
        private readonly AutoTLECheckerService _checkerService;

        public AutoTleService(IMapper mapper, IAutoTleHttpClients httpClient, AutoTleRepository repository, AutoTLECheckerService checkerService)
        {
            _mapper = mapper;
            _httpClient = httpClient;
            _repository = repository;
            _checkerService = checkerService;

            _checkerService.OnUpdate += RunAutoTleUpdate;
        }

        public async Task<AutoTleAddResponse> AddAutoTleConfiguration(AddAutoTleInformationModel addModel)
        {
            var entity = _mapper.Map<AutoTleInformations>(addModel);

            var response = await _repository.AddAsync(entity);

            return _mapper.Map<AutoTleAddResponse>(response);
        }

        // Tüm tetikleme işlemlerini kendisi burada yapar.
        public async void RunAutoTleUpdate(CancellationToken ct = default)
        {
            // WhoAmI ve ardından gerekliyse Login istekleri...
            
            var tleConfiguration = await _repository.GetAsync(x => !x.IsDeleted);

            if (tleConfiguration is null) return;

            var isAuthenticated = await _httpClient.WhoAmI();

            if(!isAuthenticated) await _httpClient.LoginAsync(tleConfiguration.UserName, tleConfiguration.Password);

            // NoradId'ler ile ilgili tle verilerini alma

            var activeTles = await GetActiveTleByNoradIds();

            // TleService'e gidecek olan bir event ile ilgili tle verilerinin update işlemi ve pass calculator durumları

            if (activeTles.Count is 0) return;

            var existingTles = await _httpClient.GetExistingTle();

            if (existingTles is null) return;

            _mapper.Map(existingTles, activeTles);
        }

        // HttpClient istekleri ile sırasıyla aşamaları tamamlayıp daha sonrasında gelen tek string metin içerisinde ilgili TLE verilerini ayrıştırır.
        // Ayrıştırma işlemi ayrı bir metod içerisinde yapılmaktadır.
        public async Task<List<ActiveTleResponses>> GetActiveTleByNoradIds()
        {
            var noradIds = (await _repository.GetAsync(x => !x.IsDeleted)).NoradIds;

            var tleResponse = await _httpClient.GetTleAsync(noradIds);

            if (string.IsNullOrEmpty(tleResponse)) return new List<ActiveTleResponses>();

            var parsedTleResponse = await ParseTleData(tleResponse);

            return parsedTleResponse;
        }

        private async Task<List<ActiveTleResponses>> ParseTleData(string tleData)
        {
            var lines = tleData.Split("\r\n").Select(x => x.Trim()).ToList();

            var result = new List<ActiveTleResponses>();

            for (int i = 0; i + 1 < lines.Count; i++)
            {
                if (lines[i].StartsWith("0 ") && lines[i + 1].StartsWith("1 ") && lines[i + 2].StartsWith("2 "))
                {
                    string satName = lines[i][2..].Trim();

                    string line1 = lines[i + 1];

                    string line2 = lines[i + 2];

                    var activeTleResponse = new ActiveTleResponses()
                    {
                        SatelliteName = satName,
                        Line1 = line1,
                        Line2 = line2,
                    };

                    result.Add(activeTleResponse);

                    i += 2;
                }
            }

            return result;
        }

        public async Task<AutoTleGeneralResponse> GetAutoTleConfigurations() => _mapper.Map<AutoTleGeneralResponse>(await _repository.GetAsync(x => !x.IsDeleted));

        public async Task<AutoTleGeneralResponse> UpdateAutoTleConfiguration(UpdateAutoTleModel updateModel)
        {
            var existingConfiguration = await _repository.GetAsync(x => x.Id == updateModel.Id);

            if (existingConfiguration is null) return null;

            var willBeUpdateResponse = await _repository.UpdateAsync(_mapper.Map<AutoTleInformations>(updateModel));

            return _mapper.Map<AutoTleGeneralResponse>(willBeUpdateResponse);
        }

        public async Task<bool> DeleteAutoTleConfiguration(Guid id)
        {
            var response = await _repository.Delete(id);

            return response;
        }
    }
}