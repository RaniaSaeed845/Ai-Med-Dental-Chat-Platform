using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Course
{
    public class CourseListResponseDto
    {
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
        public int TotalCount { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string CurrentSemester { get; set; } = string.Empty;
        public string CurrentAcademicYear { get; set; } = string.Empty;
        public string CurrentFaculty { get; set; } = string.Empty;
    }
}
