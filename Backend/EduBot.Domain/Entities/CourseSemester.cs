namespace EduBot.Domain.Entities
{
    public class CourseSemester
    {
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;
    }
}