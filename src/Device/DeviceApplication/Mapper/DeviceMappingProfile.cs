using AutoMapper;
using DeviceApplication.Models;
using DeviceApplication.Responses;
using YarganCore.Entities;
using Newtonsoft.Json;
using DeviceApplication.Responses.Base;

namespace DeviceApplication.Mapper
{
    public class DeviceMappingProfile : Profile
    {
        public DeviceMappingProfile()
        {
            CreateMap<Devices, AddSNMPDeviceModel>().ReverseMap()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CommunicationData)));

            CreateMap<Devices, AddTCPDeviceModel>().ReverseMap()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CommunicationData)));

            CreateMap<Devices, UpdateSNMPDeviceModel>().ReverseMap()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CommunicationData)));

            CreateMap<Devices, UpdateTCPModel>().ReverseMap()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.CommunicationData)));

            CreateMap<Devices, SNMPDeviceResponse>()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<SNMPCommunicationData>>(src.CommunicationData)));

            CreateMap<Devices, TCPDeviceResponse>()
                .ForMember(dest => dest.CommunicationData, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<TCPCommunicationData>>(src.CommunicationData)));

            CreateMap<Devices, BaseDeviceResponse>().ReverseMap();

            CreateMap<Pags, AddPagModel>().ReverseMap();
            CreateMap<Pags, UpdatePagModel>().ReverseMap();
            CreateMap<Pags, PagResponse>().ReverseMap();

            CreateMap<PagDevices, AddPagDeviceModel>().ReverseMap();
            CreateMap<PagDevices, UpdatePagDeviceModel>().ReverseMap();
            CreateMap<PagDevices, PagDeviceResponse>().ReverseMap();

            CreateMap<UpdateSNMPDeviceModel, Devices>().ReverseMap();
            CreateMap<UpdateTCPModel, Devices>().ReverseMap();
        }
    }
}