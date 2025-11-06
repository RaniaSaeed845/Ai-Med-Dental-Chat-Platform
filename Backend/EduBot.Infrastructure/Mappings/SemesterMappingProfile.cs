using AutoMapper;
using EduBot.Application.DTOs.Semester;
using EduBot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Mappings
{
    public class SemesterMappingProfile : Profile
    {
        public SemesterMappingProfile()
        {
            // Entity to DTO
            CreateMap<Semester, SemesterDto>()
                .ForMember(dest => dest.AcademicYearName, opt => opt.MapFrom(src => src.AcademicYear.Name));

            // CreateDto to Entity
            CreateMap<SemesterCreateDto, Semester>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicYearId, opt => opt.Ignore()) // Set manually
                .ForMember(dest => dest.AcademicYear, opt => opt.Ignore());

            // UpdateDto to Entity
            CreateMap<SemesterUpdateDto, Semester>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicYearId, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicYear, opt => opt.Ignore());
        }
    }
}
