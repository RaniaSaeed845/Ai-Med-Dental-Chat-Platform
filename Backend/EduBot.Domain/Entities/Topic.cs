namespace EduBot.Domain.Entities;

public class Topic
{
    public int Id { get; set; } 
    public string Title { get; set; } = string.Empty;


    public ICollection<CourseTopic> CourseTopics { get; set; } = new List<CourseTopic>();

    public ICollection<TextChunk> TextChunks { get; set; } = new List<TextChunk>();
}
