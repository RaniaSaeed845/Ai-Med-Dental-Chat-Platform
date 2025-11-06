using EduBot.Domain.Entities;

namespace EduBot.Domain.Interfaces;

public interface ISemanticSearchService
{
    Task<List<(TextChunk Chunk, float Score)>> SearchWithScoreAsync(string query, int studentId, int topN);
}
