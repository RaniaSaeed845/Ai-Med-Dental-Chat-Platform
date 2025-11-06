using AutoMapper;
using EduBot.Application.DTOs;
using EduBot.Application.DTOs.Doctor;
using EduBot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Mappings
{
    public class DoctorMappingProfile : Profile
    {
        public DoctorMappingProfile()
        {

            CreateMap<DoctorRegistrationDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(_ => true));


            CreateMap<DoctorRegistrationDto, Doctor>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore());


            CreateMap<(ApplicationUser user, Doctor doctor), UserProfileDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.user.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.user.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.user.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.user.PhoneNumber))
                .ForMember(dest => dest.FacultyId, opt => opt.MapFrom(src => src.doctor.FacultyId))
                .ForMember(dest => dest.FacultyName, opt => opt.Ignore());


            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.User.Id.ToString()))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.User.EmailConfirmed)) // أو أي شرط تاني
                .ForMember(dest => dest.FacultyName, opt => opt.MapFrom(src => src.Faculty.Name));

        }
    }
}
