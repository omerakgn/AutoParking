using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Mappings
{
        public class WorkerMappingProfile : Profile
    {
        public WorkerMappingProfile()
        {
            // WorkerDto -> Worker
            CreateMap<WorkerDto, Worker>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IdentityDocument, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Worker -> WorkerDto (reverse mapping)
            CreateMap<Worker, WorkerDto>();
        }
    }



}