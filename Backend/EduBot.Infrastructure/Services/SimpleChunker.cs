using EduBot.Domain.Interfaces;

namespace EduBot.Infrastructure.Services;

public class SimpleChunker : ITextChunker
{
    public IEnumerable<string> ChunkText(string text, int maxTokens, int overlapTokens = 128)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var chunks = new List<string>();

        for (int i = 0; i < words.Length; i += (maxTokens - overlapTokens))
        {
            var chunkWords = words.Skip(i).Take(maxTokens).ToArray();
            chunks.Add(string.Join(' ', chunkWords));

            if (i + maxTokens >= words.Length)
                break;
        }

        return chunks;
    }
}
