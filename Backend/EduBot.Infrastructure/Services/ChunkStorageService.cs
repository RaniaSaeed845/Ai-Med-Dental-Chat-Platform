using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;

namespace EduBot.Infrastructure.Services;

public class ChunkStorageService : IChunkStorageService
{
    private readonly ApplicationDbContext _context;

    public ChunkStorageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task StoreChunksAsync(IEnumerable<TextChunk> chunks, int topicId)
    {
        foreach (var chunk in chunks)
        {
            chunk.TopicId = topicId;
            _context.TextChunks.Add(chunk);
        }

        await _context.SaveChangesAsync();
    }
}
