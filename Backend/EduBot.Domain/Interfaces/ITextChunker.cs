namespace EduBot.Domain.Interfaces;

public interface ITextChunker
{
    IEnumerable<string> ChunkText(string text, int maxTokens = 1024, int overlapTokens = 128);
}
