namespace EduBot.Application.DTOs.AcademicYear
{
    public class AcademicYearDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public int SemestersCount { get; set; }
    }
}
