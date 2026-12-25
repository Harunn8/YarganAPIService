using AutoMapper;
using SatopsApplication.HttpClients.Clients.Base;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using SatopsApplication.Services.Base;
using SGPdotNET.CoordinateSystem;
using SGPdotNET.Observation;
using SGPdotNET.Util;
using System.Diagnostics;
using System.Globalization;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace SatopsApplication.Services
{
    public class TleService : ITleService
    {
        private readonly TleRepository _repository;
        private readonly IMapper _mapper;
        private readonly IRuleApiHttpClients _ruleApiClient;

        public TleService(TleRepository repository, IMapper mapper, IRuleApiHttpClients ruleApiClient)
        {
            _repository = repository;
            _mapper = mapper;
            _ruleApiClient = ruleApiClient;
        }


        // Girilen bilgilerin ardından response olarak geçişleri dönecektir.
        public async Task<List<SatellitePassResponseFromTle>> AddTle(AddTleModel addModel)
        {
            Stopwatch st = new();

            st.Start();

            var alreadyTle = await GetTle();

            if (alreadyTle != null) await DeleteTle();

            var entity = _mapper.Map<YarganCore.Entities.Tle>(addModel);

            if (addModel.TleData.Count is 0) return null;

            var tleActivity = await CheckTleActivity(addModel.TleData);

            if (tleActivity.Contains("invalid")) return null;

            var response = await _repository.AddAsync(entity);

            var passes = await GetActivePasses(response);

            st.Stop();

            Console.WriteLine($"Add result seconds {st.Elapsed}");

            return passes;
        }

        public async Task<List<SatellitePassResponseFromTle>> GetSchedules()
        {
            Stopwatch st = new();

            st.Start();

            var tleData = await _repository.GetTleByDefault();

            if (tleData is null) return null;

            var response =  await GetActivePasses(tleData);

            st.Stop();

            Console.WriteLine($"GetSchedules elapsed {st.Elapsed}");

            return response;
        }

        private async Task<List<SatellitePassResponseFromTle>> GetActivePasses(YarganCore.Entities.Tle tleModel)
        {
            Stopwatch st = new();

            st.Start();

            if (tleModel == null) return null;

            var passes = new List<SatellitePassResponseFromTle>();

            var locations = new GeodeticCoordinate(Angle.FromDegrees(tleModel.Latitude), Angle.FromDegrees(tleModel.Longitude), tleModel.Altitude);

            var groundStation = new GroundStation(locations);

            var turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(tleModel.StartAt, DateTimeKind.Unspecified), turkeyTimeZone);

            var endUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(tleModel.EndAt, DateTimeKind.Unspecified), turkeyTimeZone);

            foreach (var tle in tleModel.TleData)
            {
                try
                {
                    var satellite = new Satellite(tle.SatelliteName, tle.Line1, tle.Line2);

                    var observation = groundStation.Observe(satellite, startUtc, endUtc, TimeSpan.FromSeconds(2), Angle.FromDegrees(tleModel.MinElevation), clipToStartTime: true, clipToEndTime: true, resolution: 5);

                    if (observation.Count == 0) continue;

                    foreach (var pass in observation)
                    {
                        var passResponse = new SatellitePassResponseFromTle
                        {
                            Name = pass.Satellite.Name,
                            AOS = TimeZoneInfo.ConvertTimeFromUtc(pass.Start, turkeyTimeZone),
                            LOS = TimeZoneInfo.ConvertTimeFromUtc(pass.End, turkeyTimeZone),
                            Duration = Convert.ToString((pass.End - pass.Start).TotalMinutes),
                            MaximumElevation = Math.Round(pass.MaxElevation.Degrees,4)
                        };

                        passes.Add(passResponse);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Tle data is invalid. See details ----> {ex.Message}");
                }
            }

            st.Stop();

            Console.WriteLine($"Get passes result {st.Elapsed}");

            return passes.OrderBy(x => x.AOS).ToList();
        }

        public async Task<bool> DeleteTle() => await _repository.DeleteAll();

        // SatellitePassService içerisinde AutoSchedule işlemi için gerekli olan uyduları getirmek için kullanılacak method.
        public async Task<List<SatellitePassResponseFromTle>> GetPassesFromTle()
        {
            var tleData = await _repository.GetTleByDefault();

            if (tleData == null) return null;

            var passes = await GetActivePasses(tleData);

            return passes;
        }

        public async Task<TleResponse> GetTle() => _mapper.Map<TleResponse>(await _repository.GetTleByDefault());

        public async Task<List<ActiveTleResponses>> GetActiveTle(string satelliteName)
        {
            if (string.IsNullOrWhiteSpace(satelliteName)) return null;

            var response = await _ruleApiClient.GetActiveTleResponse(satelliteName);

            return response;
        }

        public async Task<TleResponse> UpdateTle(UpdateTleModel updateModel)
        {
            try
            {
                var existingTle = await _repository.GetAsync(x => x.Id == updateModel.Id);

                if (existingTle is null) return null;

                _mapper.Map(existingTle, updateModel);

                await _repository.UpdateAsync(existingTle);

                return _mapper.Map<TleResponse>(existingTle);
            }

            catch (Exception ex) { return null; }
        }

        public async Task<List<string>> CheckTleActivity(List<TleData> tleData)
        {
            var responseList = new List<string>();

            foreach (var tle in tleData)
            {
                var line1 = tle.Line1;

                string epochTimeRaw = line1.Substring(18, 14).Trim();

                var year = int.Parse(epochTimeRaw.Substring(0, 2));

                var day = double.Parse(epochTimeRaw.Substring(2), CultureInfo.InvariantCulture);

                int currentYear = year >= 50 ? 1900 + year : 2000 + year;

                var time = new DateTime(currentYear, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(day - 1); // epoch tanımlanma zamanı

                if (time.AddDays(2) <= DateTime.Now) responseList.Add(tle.SatelliteName);

                continue;
            }

            return responseList.Any() ? responseList : new List<string>();
        }
    }
}