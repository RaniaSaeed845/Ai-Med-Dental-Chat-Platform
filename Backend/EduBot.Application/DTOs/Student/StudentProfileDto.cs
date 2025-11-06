using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Student
{
    public class StudentProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Faculty information
        public string FacultyName { get; set; }

        // Academic Year information
        public string AcademicYearName { get; set; }

        // Semester information
        public string SemesterName { get; set; }

        // Selected Course (if any)
        public int? SelectedCourseId { get; set; }
        public string? SelectedCourseName { get; set; }

        public bool IsActive { get; set; }
    }
}
