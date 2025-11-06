using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs
{
    public class UserProfileDto
    {
        public int Id { get; set; } 
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }


        public string? FacultyName { get; set; }
        public string? AcademicYearName { get; set; }
        public string? SemesterName { get; set; }
        public int? SelectedCourseId { get; set; }
        public string? SelectedCourseName { get; set; }

        // Doctor-specific
        public int? FacultyId { get; set; }   // نستخدمه فقط مع الدكتور
    }

}
