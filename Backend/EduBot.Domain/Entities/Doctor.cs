using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Domain.Entities
{
    public class Doctor
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int? SelectedCourseId { get; set; }
        public Course? SelectedCourse { get; set; }

        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; }
    }
}
