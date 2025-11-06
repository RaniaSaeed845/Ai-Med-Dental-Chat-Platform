using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Doctor
{
    public class DoctorDto
    {
        public string Id { get; set; } // ApplicationUserId
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public string FacultyName { get; set; }
    }
}
