using EduBot.Domain.Entities;

namespace EduBot.Domain.Interfaces;

public interface IChunkStorageService
{
    Task StoreChunksAsync(IEnumerable<TextChunk> chunks, int topicId);
}
