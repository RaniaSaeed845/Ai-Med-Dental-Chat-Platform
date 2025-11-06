using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Semester
{
    public class SemesterCreateDto
    {
        [Required(ErrorMessage = "Semester name required")]
        [StringLength(100, ErrorMessage = "Semester name must be less than 100 characters.")]
        public string Name { get; set; }

    }
}
