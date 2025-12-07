
using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Mappings
{
    
public class ParkingSpotMappingProfile : Profile
    {
        public ParkingSpotMappingProfile()
        {
            // ParkingSpotDto -> ParkingSpot
            CreateMap<ParkingSpotDto, ParkingSpot>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // ParkingSpot -> ParkingSpotDto (reverse mapping)
            CreateMap<ParkingSpot, ParkingSpotDto>();



             CreateMap<ParkingSpotEditByWorkerDto, ParkingSpot>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
                
            // Entity'den DTO'ya mapping (gerekirse)
            CreateMap<ParkingSpot, ParkingSpotEditByWorkerDto>();
        }
    }

}