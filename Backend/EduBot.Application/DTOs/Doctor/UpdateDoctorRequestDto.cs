using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Doctor
{
    public class UpdateDoctorRequest
    {
        public string FullName { get; set; }
        public int FacultyId { get; set; }
    }
}
