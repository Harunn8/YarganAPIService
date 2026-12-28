using AutoMapper;
using EventBusBrokers.Services.Base;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using SatopsApplication.Services.Base;
using YarganCore.Entities;
using YarganCore.Repositories;
using Serilog;
using RuleApplication.Models;
using RuleApplication.Responses;
using SatopsApplication.HttpClients.Clients.Base;
using SGPdotNET.CoordinateSystem;
using SGPdotNET.Util;
using SGPdotNET.Observation;
using Newtonsoft.Json;

namespace SatopsApplication.Services
{
    public class SatellitePassService : ISatellitePassService
    {
        private readonly SatellitePassesRepository _repository;
        private readonly IMqttConnection _mqtt;
        private readonly IMapper _mapper;
        //private readonly ITleService _tleService;
        private readonly IRuleApiHttpClients _ruleapiClient;
        private readonly IGroundStationService _groundStationService;

        public SatellitePassService(SatellitePassesRepository repository, IMqttConnection mqtt, IMapper mapper, IRuleApiHttpClients ruleApiClient, IGroundStationService groundStationService)
        {
            _repository = repository;
            _mqtt = mqtt;
            _mapper = mapper;
            _ruleapiClient = ruleApiClient;
            _groundStationService = groundStationService;

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();
        }

        public async Task<SatellitePassResponse> AddPass(AddSatelliteModel addModel)
        {
            var entity = _mapper.Map<SatellitePasses>(addModel);

            var response = await _repository.AddAsync(entity);

            return _mapper.Map<SatellitePassResponse>(response);
        }

        public async Task<List<SatellitePassResponse>> AddPasses(List<AddSatelliteModel> addModel)
        {
            var entities = _mapper.Map<List<SatellitePasses>>(addModel);

            var response = await _repository.AddPasses(entities);

            return _mapper.Map<List<SatellitePassResponse>>(response);
        }

        // Db'ye eklenecek geçişlerin çakışma, öncelikli gibi durumları göz önüne alarak yapılandırmasını sağlayan methottur.
        public async Task<List<SatellitePassResponse>> AddPassesFromTle(List<AddPassesScheduleModel> addPassesFromTleModel)
        {
            var willBeSchedulePasses = _mapper.Map<List<SatellitePasses>>(addPassesFromTleModel).Where(x => x.AOS > DateTime.Now).ToList();

            // Kaydedilecek geçiş yoksa mevcut plan korunur.
            if (willBeSchedulePasses.Count == 0) return new List<SatellitePassResponse>();

            var response = await _repository.ReplacePassesByStations(willBeSchedulePasses);

            return _mapper.Map<List<SatellitePassResponse>>(response);
        }


        // Track seçilen geçişlerin çakışma ve öncelik durumlarına göre geçiş planlamalarını yapar ve işlemleri yürütür.
        public async Task<bool> AutoStartOrStop(bool status)
        {
            if (!status)
            {
                var response = await DisableJobs();

                return response;
            }

            _mqtt.PublishMessageAsync("Satops/Jobs", "Auto Scheduler Started");

            var willBeSchedulePasses = await _repository.GetQueryable(x => x.AOS > DateTime.Now && x.Status == PassStatus.SelectTracking);

            if (willBeSchedulePasses.Count == 0) return false;

            var createdJobCount = 0;

            // Her istasyonun anteni ayrıdır, çakışma yalnızca aynı istasyonun geçişleri arasında aranır.
            foreach (var stationPasses in willBeSchedulePasses.GroupBy(x => x.GroundStationId))
            {
                var station = await _groundStationService.GetStationById(stationPasses.Key);

                if (station is null)
                {
                    Log.Error($"Ground station {stationPasses.Key} not found. {stationPasses.Count()} passes could not schedule");

                    continue;
                }

                foreach (var pass in SelectTrackPasses(stationPasses, station.SetupTime))
                {
                    if (await CreatePassJob(pass, station)) createdJobCount++;
                }
            }

            return createdJobCount > 0;
        }

        // Çakışan iki geçişten önemli olanı, ikisi de önemli değilse sonra başlayanı seçer.
        private List<SatellitePasses> SelectTrackPasses(IEnumerable<SatellitePasses> passes, int setupTimeSeconds)
        {
            var trackPasses = new List<SatellitePasses>();

            foreach (var pass in passes.OrderBy(x => x.AOS))
            {
                var previousPass = trackPasses.LastOrDefault();

                if (previousPass != null && IsOverlap(previousPass.AOS, previousPass.LOS, pass.AOS, pass.LOS, setupTimeSeconds))
                {
                    var skippedPass = previousPass.IsImportent ? pass : previousPass;

                    skippedPass.Status = PassStatus.Skipped;

                    Log.Information($"{skippedPass.Name} AOS {skippedPass.AOS} skipped");

                    _mqtt.PublishMessageAsync("Satops/Jobs", $"{skippedPass.Name} AOS {skippedPass.AOS} skipped");

                    if (skippedPass == pass) continue;

                    trackPasses.Remove(previousPass);
                }

                trackPasses.Add(pass);
            }

            return trackPasses;
        }

        private async Task<bool> CreatePassJob(SatellitePasses pass, GroundStationResponse station)
        {
            var tle = station.TleDatas.FirstOrDefault(x => x.SatelliteName.Equals(pass.Name));

            var policyScript = await CreateSatopsScript(pass, station, tle);

            if (policyScript == null)
            {
                Log.Error($"{pass.Name} policy script could not create");

                return false;
            }

            var cronPolicyModel = new AddCronPolicyModel
            {
                Name = policyScript.Name,
                CronFormat = string.Empty,
                ForOnce = true,
                StartAt = pass.AOS.AddSeconds(-station.SetupTime),
                EndAt = pass.LOS,
                PolicyScriptId = policyScript.Id
            };

            var addCronPolicyResponse = await _ruleapiClient.AddCronPolicy(cronPolicyModel);

            if (addCronPolicyResponse == null)
            {
                _mqtt.PublishMessageAsync("Satops/Jobs", $"{pass.Name} cron job could not created");

                Log.Error($"{pass.Name} cron job could not create");

                return false;
            }

            var isStarted = await _ruleapiClient.StartCronPolicy(addCronPolicyResponse.Id);

            if (!isStarted)
            {
                Log.Error($"{pass.Name} cron job could not start");

                return false;
            }

            _mqtt.PublishMessageAsync("Satops/Jobs", $"{pass.Name} job created");

            Log.Information($"{pass.Name} cron job created");

            return true;
        }

        private bool IsOverlap(DateTime pass1Aos, DateTime pass1Los, DateTime pass2Aos, DateTime pass2Los, int setupIntervalSeconds)
        {
            TimeSpan setup = TimeSpan.FromSeconds(setupIntervalSeconds);

            bool pass1IsCompletelyBeforePass2 = (pass1Los + setup) <= pass2Aos;

            bool pass2IsCompletelyBeforePass1 = (pass2Los + setup) <= pass1Aos;

            bool doesNotOverlap = pass1IsCompletelyBeforePass2 || pass2IsCompletelyBeforePass1;

            return !doesNotOverlap;
        }

        public async Task<bool> DeleteAllPasses()
        {
            var response = await _repository.DeleteAll();

            _mqtt.PublishMessageAsync("Satops/Jobs", "Passes Disabled");

            return response == true ? true : false;
        }

        private async Task<PolicyScriptResponse> CreateSatopsScript(SatellitePasses pass, GroundStationResponse groundStation, TleData tle)
        {
            if (pass.PolicyScriptId == Guid.Empty) pass.PolicyScriptId = Guid.Parse("01a07bfc-71f0-782a-a22f-e6f1d864249f");

            var policyScript = await _ruleapiClient.GetPolicyScript(pass.PolicyScriptId);

            var requestTemplate = new
            {
                SatellitePasses = pass,
                GroundStation = groundStation,
                Tle = tle
            };

            // Script C# olarak derlendiği için JSON, tırnakları kaçırılmış bir string olarak gömülür.
            var requstBody = JsonConvert.ToString(JsonConvert.SerializeObject(requestTemplate));

            // Herhangi bir script seçimi yoksa default script atanır.
            if (policyScript == null) policyScript = await _ruleapiClient.GetPolicyScript(Guid.Parse("01a07bfc-71f0-782a-a22f-e6f1d864249f"));

            // PTM üretilemezse GetPTMFile exception fırlatır, RuleEngine hatayı yazar ve script'in devamı çalışmaz.
            var defaultScript = @$"SendMqttMessage(""Satops/Jobs"",""Pass Started"");
                                    var requestBody = {requstBody}; 
                                    var ptmResponse = GetPTMFile(requestBody);" ;

            var script = defaultScript + policyScript.Script;

            var addPolicyScriptRequest = new AddScriptModel
            {
                Name = $"{pass.Name}_{pass.AOS}",
                Script = script
            };

            var policyScriptResponse = await _ruleapiClient.AddPolicyScript(addPolicyScriptRequest);

            if (policyScriptResponse == null)
            {
                Log.Warning($"Script could not create. {pass.Name} tracking stopped");

                return null;
            }

            return policyScriptResponse;
        }

        private async Task<bool> DisableJobs()
        {
            var passes = await _repository.GetQueryable(x => x.Status == PassStatus.Queued || x.Status == PassStatus.Tracking || x.Status == PassStatus.SelectTracking);

            if (passes.Count == 0) return false;

            passes.ForEach(x => x.Status = PassStatus.Canceled);

            await _repository.UpdateRange(passes);

            _mqtt.PublishMessageAsync("Satops/Jobs", "All Passes Canceled");

            return true;
        }

        public async Task<bool> DeletePassbyId(Guid id) => await _repository.Delete(id);

        public async Task<List<SatellitePassResponse>> GetAllPasses() => _mapper.Map<List<SatellitePassResponse>>(await _repository.GetAllAsync());

        public async Task<SatellitePassResponse> GetPassById(Guid id) => _mapper.Map<SatellitePassResponse>(await _repository.GetById(id));

        public async Task<SatellitePassResponse> UpdatePass(UpdateSatelliteModel updateModel)
        {
            var entity = _mapper.Map<SatellitePasses>(updateModel);

            var response = await _repository.UpdateAsync(entity);

            return _mapper.Map<SatellitePassResponse>(response);
        }

        public async Task<IEnumerable<SatellitePassResponseFromTle>> GetSchedules(Guid stationId)
        {
            // Station ve tle verileri çekilir. Burada hepsi de alınabilir ya da ilgili station'da

            var groundStation = await _groundStationService.GetStationById(stationId);

            if(groundStation is null) return new List<SatellitePassResponseFromTle>();

            // Station ve TLE verileri ile ilgili geçişler bulunur.

            var schedules = await GetSchedulesFromGroundStationAndTLE(groundStation);

            if (!schedules.Any() || schedules is null) return new List<SatellitePassResponseFromTle>();

            return schedules;
        }

        private async Task<IEnumerable<SatellitePassResponseFromTle>> GetSchedulesFromGroundStationAndTLE(GroundStationResponse groundStation)
        {
            var passes = new List<SatellitePassResponseFromTle>();

            var locations = new GeodeticCoordinate(Angle.FromDegrees(groundStation.Latitude), Angle.FromDegrees(groundStation.Longitude), groundStation.Altitude / 1000.0);

            var station = new GroundStation(locations);

            var turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(groundStation.StartAt, DateTimeKind.Unspecified), turkeyTimeZone);

            var endUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(groundStation.EndAt, DateTimeKind.Unspecified), turkeyTimeZone);

            foreach(var tle in groundStation.TleDatas)
            {
                try
                {
                    var satellite = new Satellite(tle.SatelliteName, tle.Line1, tle.Line2);

                    var observation = station.Observe(satellite, startUtc, endUtc, TimeSpan.FromSeconds(2), Angle.FromDegrees(groundStation.MinElevation),
                        clipToStartTime: true, clipToEndTime: true, resolution: 5);

                    passes.AddRange(observation.Select(schedule => new SatellitePassResponseFromTle
                    {
                        Name = schedule.Satellite.Name,
                        AOS = TimeZoneInfo.ConvertTimeFromUtc(schedule.Start, turkeyTimeZone),
                        LOS = TimeZoneInfo.ConvertTimeFromUtc(schedule.End, turkeyTimeZone),
                        Duration = Convert.ToString((schedule.End - schedule.Start).TotalMinutes),
                        MaximumElevation = Math.Round(schedule.MaxElevation.Degrees, 4)
                    }));
                }
                catch (Exception ex)
                {
                    // TLE'si okunamayan ya da hesaplanamayan uydu atlanır, istasyonun diğer uyduları etkilenmez.
                    Log.Error(ex, "{SatelliteName} skipped for station {StationName}. Passes could not be calculated", tle.SatelliteName, groundStation.Name);
                }
            }

            return  passes.OrderBy(x => x.AOS).ToList();
        }

        public async Task<List<MultiStationSchedulesResponse>> GetSchedulesByGroundStations(List<Guid> stationId)
        {
            var result = new List<MultiStationSchedulesResponse>();

            foreach (var station in stationId)
            {
                var response = await GetSchedules(station);

                result.Add(new MultiStationSchedulesResponse
                {
                    StationId = station,
                    Passes = response
                });
            }

            return result;
        }
    }
}