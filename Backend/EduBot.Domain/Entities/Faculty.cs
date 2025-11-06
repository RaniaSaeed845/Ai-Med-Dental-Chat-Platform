using System.ComponentModel.DataAnnotations;

namespace EduBot.Domain.Entities
{
    public class Faculty
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        public virtual ICollection<AcademicYear> AcademicYears { get; set; } = new List<AcademicYear>();

    }
}