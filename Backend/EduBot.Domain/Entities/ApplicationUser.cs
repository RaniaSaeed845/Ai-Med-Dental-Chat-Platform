using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Domain.Entities
{
    public class ApplicationUser : IdentityUser<int>
    {

        [Required]
        [StringLength(100,ErrorMessage ="Your Name must be 3:100 chars",MinimumLength =3)]
        public string FullName { get; set; }


        // Navigation Properties
        public Student? Student { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
