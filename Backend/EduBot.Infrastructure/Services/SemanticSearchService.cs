using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;
using EduBot.Infrastructure.Utils;
using Microsoft.EntityFrameworkCore;

namespace EduBot.Infrastructure.Services;

public class SemanticSearchService : ISemanticSearchService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmbeddingGenerator _embedding;

    public SemanticSearchService(ApplicationDbContext context, IEmbeddingGenerator embedding)
    {
        _context = context;
        _embedding = embedding;
    }

    public async Task<List<(TextChunk Chunk, float Score)>> SearchWithScoreAsync(string query, int userId, int topN)
    {
        // البحث عن الطالب المرتبط بالمستخدم
        var student = await _context.Students
            .Include(s => s.SelectedCourse)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student?.SelectedCourseId == null)
            throw new Exception("User has not selected a course");

        var chunks = await _context.TextChunks
            .Include(c => c.Topic)
                .ThenInclude(t => t.CourseTopics)
            .Where(c => c.Topic.CourseTopics.Any(ct => ct.CourseId == student.SelectedCourseId))
            .AsNoTracking()
            .ToListAsync();


        var queryEmbedding = await _embedding.GenerateEmbeddingAsync(query);

        var results = chunks
            .Select(chunk => new
            {
                Chunk = chunk,
                Score = VectorUtils.CosineSimilarity(chunk.EmbeddingVector, queryEmbedding)
            })
            .OrderByDescending(x => x.Score)
            .Take(topN)
            .Select(x => (x.Chunk, x.Score))
            .ToList();

        return results;
    }



}
