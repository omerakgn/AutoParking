using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Mappings
{
    
public class PricingMappingProfile : Profile
    {
        public PricingMappingProfile()
        {
            // PricingDto -> Pricing
            CreateMap<PricingDto, Pricing>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // Pricing -> PricingDto (reverse mapping)
            CreateMap<Pricing, PricingDto>();
        }
    }
    
}