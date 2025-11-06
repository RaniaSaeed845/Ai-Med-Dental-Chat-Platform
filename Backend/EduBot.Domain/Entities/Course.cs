using System.ComponentModel.DataAnnotations.Schema;

namespace EduBot.Domain.Entities;

public class Course
{
    public int Id { get; set; } 
    public string Name { get; set; } = string.Empty;




    // Navigation Properties

    public ICollection<CourseSemester> CourseSemesters { get; set; } = new List<CourseSemester>();

    public ICollection<CourseTopic> CourseTopics { get; set; } = new List<CourseTopic>();
}
