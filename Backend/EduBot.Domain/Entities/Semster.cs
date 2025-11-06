using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduBot.Domain.Entities
{
    public class Semester
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } // e.g., "Fall 2024", "Spring 2025"
        
        // Foreign Key
        [Required]
        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }

        // Navigation Properties

        public virtual AcademicYear AcademicYear { get; set; } = null!;
        public ICollection<CourseSemester> CourseSemesters { get; set; } = new List<CourseSemester>();
    }
}