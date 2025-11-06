using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduBot.Domain.Entities
{
    public class AcademicYear
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } // e.g., "First Year", "Second Year"

        // Foreign Key
        [Required]
        [ForeignKey("Faculty")]
        public int FacultyId { get; set; }

        public virtual Faculty Faculty { get; set; } = null!;

        public virtual ICollection<Semester> Semesters { get; set; } = new List<Semester>();


    }
}