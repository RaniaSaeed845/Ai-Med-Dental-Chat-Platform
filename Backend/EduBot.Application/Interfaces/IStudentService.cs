using EduBot.Application.DTOs;
using EduBot.Application.DTOs.AcademicYear;
using EduBot.Application.DTOs.Course;
using EduBot.Application.DTOs.Login;
using EduBot.Application.DTOs.Semester;
using EduBot.Application.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface IStudentService
    {
        Task<StudentRegistrationResponseDto> RegisterStudentAsync(StudentRegistrationDto model);
        Task<IEnumerable<FacultyDto>> GetFacultiesAsync();
        Task<IEnumerable<AcademicYearDto>> GetAcademicYearsByFacultyAsync(int facultyId);
        Task<IEnumerable<SemesterDto>> GetSemestersByAcademicYearAsync(int academicYearId);
        Task<CourseListResponseDto> GetAvailableCoursesForStudentAsync(int studentId);
        Task<SelectCourseResponseDto> SelectCourseAsync(int studentId, int courseId);
        Task<StudentProfileDto> GetStudentProfileAsync(int studentId);
        Task<LoginResponseDto> LoginAsync(LoginDto model);
    }
}
