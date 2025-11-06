using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.AcademicYear
{
    public class AcademicYearUpdateDto
    {
        [Required(ErrorMessage = "Academic year name is required")]
        [StringLength(100, ErrorMessage = "The academic year name must be less than 100 characters.")]
        public string Name { get; set; }

    }
}
