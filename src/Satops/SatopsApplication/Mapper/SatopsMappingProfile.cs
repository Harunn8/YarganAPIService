using AutoMapper;
using SatopsApplication.Models;
using SatopsApplication.Responses;
using YarganCore.Entities;

namespace SatopsApplication.Mapper
{
    public class SatopsMappingProfile : Profile
    {
        public SatopsMappingProfile()
        {
            CreateMap<SatellitePasses, SatellitePassResponse>().ReverseMap();
            CreateMap<SatellitePasses, AddSatelliteModel>().ReverseMap();
            CreateMap<SatellitePasses, UpdateSatelliteModel>().ReverseMap();
            CreateMap<SatellitePasses, AddPassesScheduleModel>().ReverseMap();

            CreateMap<SatellitePasses, SatellitePassResponseFromTle>().ReverseMap();
            CreateMap<SatellitePassResponse, SatellitePassResponseFromTle>().ReverseMap();

            CreateMap<AutoTleInformations, AddAutoTleInformationModel>().ReverseMap();
            CreateMap<AutoTleInformations, AutoTleAddResponse>().ReverseMap();
            CreateMap<AutoTleInformations, UpdateAutoTleModel>();
            CreateMap<AutoTleInformations, AutoTleGeneralResponse>().ReverseMap();

            CreateMap<GroundStations, AddGroundModel>().ReverseMap();
            CreateMap<GroundStations, UpdateGroundStationModel>().ReverseMap();
            CreateMap<GroundStations, GroundStationResponse>().ReverseMap();
        }
    }
}