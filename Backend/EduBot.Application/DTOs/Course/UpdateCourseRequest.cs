using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Course
{
    public class UpdateCourseRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public List<int> SemesterIds { get; set; } = new List<int>();
    }
}
