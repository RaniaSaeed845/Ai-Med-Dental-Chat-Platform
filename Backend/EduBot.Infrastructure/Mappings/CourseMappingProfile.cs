using AutoMapper;
using EduBot.Application.DTOs.Course;
using EduBot.Domain.Entities;
using System.Linq;

namespace EduBot.Infrastructure.Mappings
{
    public class CourseMappingProfile : Profile
    {
        public CourseMappingProfile()
        {
            // Entity -> Dto
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.SemesterId,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.SemesterId ?? 0;
                    }))
                .ForMember(dest => dest.SemesterName,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.Semester?.Name ?? string.Empty;
                    }))
                .ForMember(dest => dest.AcademicYearId,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.Semester?.AcademicYearId ?? 0;
                    }))
                .ForMember(dest => dest.AcademicYearName,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.Semester?.AcademicYear?.Name ?? string.Empty;
                    }))
                .ForMember(dest => dest.FacultyId,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.Semester?.AcademicYear?.FacultyId ?? 0;
                    }))
                .ForMember(dest => dest.FacultyName,
                    opt => opt.MapFrom((src, dest, destMember, context) =>
                    {
                        var studentSemesterId = (int?)context.Items["StudentSemesterId"];
                        var match = src.CourseSemesters.FirstOrDefault(cs => cs.SemesterId == studentSemesterId);
                        return match?.Semester?.AcademicYear?.Faculty?.Name ?? string.Empty;
                    }));

            // Create Request -> Entity
            CreateMap<CreateCourseRequest, Course>();

            // Update Request -> Entity
            CreateMap<UpdateCourseRequest, Course>();
        }
    }
}
