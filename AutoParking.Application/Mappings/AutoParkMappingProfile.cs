using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Mappings
{
    public class AutoParkMappingProfile : Profile
    {
        public AutoParkMappingProfile()
        {
            // AutoParkRequestDto -> AutoPark
            CreateMap<AutoParkRequestDto, AutoPark>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Info, opt => opt.MapFrom(src => src.Info));

            // AutoParkInfoDto -> AutoParkInfo
            CreateMap<AutoParkInfoDto, AutoParkInfo>()

                .ForMember(dest => dest.OwnerId, opt => opt.Ignore());

            // AutoParkInfo -> AutoParkInfoDto (reverse mapping)
            CreateMap<AutoParkInfo, AutoParkInfoDto>();

            // AutoPark -> AutoParkRequestDto (reverse mapping)
            CreateMap<AutoPark, AutoParkRequestDto>();
        }
    }

    


    

   
    
}