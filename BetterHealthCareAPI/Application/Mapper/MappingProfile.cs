using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Domain.Models;

namespace BetterHealthCareAPI.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Patient, PatientDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            
            CreateMap<Procedure, ProcedureDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            
            CreateMap<MedicalFile, MedicalFileDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            
            CreateMap<PatientAction, PatientActionDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

        }
    }
}
