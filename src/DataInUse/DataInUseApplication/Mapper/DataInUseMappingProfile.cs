using AutoMapper;
using DataInUseApplication.Models;
using DataInUseApplication.Responses;
using YarganCore.Entities;

namespace DataInUseApplication.Mapper
{
    public class DataInUseMappingProfile : Profile
    {
        public DataInUseMappingProfile()
        {
            CreateMap<DataInUse, AddDataInUseModel>().ReverseMap();
            CreateMap<DataInUse, DataInUseResponse>().ReverseMap();
            CreateMap<DataInUse, UpdateDataInUseModel>().ReverseMap();
        }
    }
}