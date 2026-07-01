using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Domain.Models;

namespace BetterHealthCareAPI.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ── v1 ────────────────────────────────────────────────────────────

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

            // ── v2 ────────────────────────────────────────────────────────────

            CreateMap<Icpc, IcpcDto>().ReverseMap();

            CreateMap<HealthProfessional, HealthProfessionalDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<HealthProfessional, CreateHealthProfessionalDto>().ReverseMap();

            CreateMap<HealthProblem, HealthProblemDto>().ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Icpc, opt => opt.Ignore())
                .ForMember(dest => dest.Episodes, opt => opt.Ignore());

            CreateMap<HealthProblem, CreateHealthProblemDto>().ReverseMap();

            CreateMap<Episode, EpisodeDto>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Name))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.HealthProblem, opt => opt.Ignore());

            CreateMap<Episode, EpisodeSummaryDto>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Name));

            CreateMap<Episode, CreateEpisodeDto>().ReverseMap();

            CreateMap<Soap, SoapDto>().ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Episode, opt => opt.Ignore());

            CreateMap<Soap, CreateSoapDto>().ReverseMap();
        }
    }
}
