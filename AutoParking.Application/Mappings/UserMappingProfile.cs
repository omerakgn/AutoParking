using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserDto, User>()
                .ForMember(dest => dest.IsConfirmed, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IdentityDocument, opt => opt.Ignore())
                .ForMember(dest => dest.CommercialLicense, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedAt, opt => opt.Ignore())
                .ForMember(dest => dest.RejectionReason, opt => opt.Ignore());


            // Entity -> DTO (gerekirse response için)
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.IdentityDocument, opt => opt.Ignore())
                .ForMember(dest => dest.CommercialLicense, opt => opt.Ignore());
    }
}