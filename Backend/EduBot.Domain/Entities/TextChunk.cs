namespace EduBot.Domain.Entities;

public class TextChunk
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public int PageNumber { get; set; }

    public float[] EmbeddingVector { get; set; } = Array.Empty<float>();

    public int TopicId { get; set; }
    public Topic Topic { get; set; } = default!;
}
