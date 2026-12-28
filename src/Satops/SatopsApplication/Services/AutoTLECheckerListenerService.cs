using AutoMapper;
using Newtonsoft.Json;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using System.Net.Http.Json;

namespace SatopsApplication.Services
{
    public class AutoTLECheckerListenerService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IMapper _mapper;

        public AutoTLECheckerListenerService(AutoTLECheckerService checkerService, IHttpClientFactory clientFactory, IMapper mapper)
        {
            _clientFactory = clientFactory;

            //checkerService.UpdateTleEvent += OnTLEUpdate;

            _mapper = mapper;
        }

        //private async void OnTLEUpdate(List<ActiveTleResponses> tleResponseModel)
        //{
        //    try
        //    {
        //        var client = _clientFactory.CreateClient("TleAPIClient");

        //        client.BaseAddress = new Uri("http://localhost:5131/");

        //        var existingTleInformation = await client.GetAsync("api/Tle/GetTle");

        //        if (existingTleInformation?.StatusCode != System.Net.HttpStatusCode.OK) return;

        //        var information = JsonConvert.DeserializeObject<TleResponse>(await existingTleInformation.Content.ReadAsStringAsync());

        //        if (information is null) return;

        //        var mappedModel = _mapper.Map<TleResponse>(information);

        //        var updateModel = _mapper.Map<UpdateTleModel>(mappedModel);

        //        var updateResponse = await client.PutAsJsonAsync("api/Tle/UpdateTle", updateModel);

        //        if (updateResponse?.StatusCode != System.Net.HttpStatusCode.OK) return;

        //        Console.WriteLine($"INFORMATION !!!!!!!!!!!   !!!!!!!!!!!!!!!!!!!!!!!!!! TLE datas was update: Time {DateTime.Now}");
        //    }
        //    catch (Exception ex) { }
        //}
    }
}
