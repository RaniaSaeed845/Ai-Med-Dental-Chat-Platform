using AutoMapper;
using EduBot.Application.DTOs.AcademicYear;
using EduBot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Mappings
{
    public class AcademicYearMappingProfile : Profile
    {
        public AcademicYearMappingProfile()
        {
            // AcademicYear Entity to DTO mappings
            CreateMap<AcademicYear, AcademicYearDto>()
                .ForMember(dest => dest.FacultyName, opt => opt.MapFrom(src => src.Faculty.Name))
                .ForMember(dest => dest.SemestersCount, opt => opt.Ignore()); // Will be set manually in service

            // DTO to AcademicYear Entity mappings
            CreateMap<AcademicYearCreateDto, AcademicYear>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.FacultyId, opt => opt.Ignore()) // Will be set manually in service
                .ForMember(dest => dest.Faculty, opt => opt.Ignore())
                .ForMember(dest => dest.Semesters, opt => opt.Ignore());
            //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Will be set manually in service
            //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<AcademicYearUpdateDto, AcademicYear>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.FacultyId, opt => opt.Ignore())
                .ForMember(dest => dest.Faculty, opt => opt.Ignore())
                .ForMember(dest => dest.Semesters, opt => opt.Ignore());
                //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore()); // Will be set manually in service
        }
    }
}
