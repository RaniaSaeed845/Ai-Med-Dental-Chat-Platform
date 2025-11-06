using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Semester
{
    public class SemesterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for courses count
        public int CoursesCount { get; set; }
    }
}
