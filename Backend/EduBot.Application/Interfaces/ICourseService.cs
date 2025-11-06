using EduBot.Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface ICourseService
    {
        Task<CourseDto> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseDto> UpdateCourseAsync(UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(int id);
        Task<CourseDto> GetCourseByIdAsync(int id);
        Task<IEnumerable<CourseDto>> GetCoursesBySemesterIdAsync(int semesterId);
    }
}
