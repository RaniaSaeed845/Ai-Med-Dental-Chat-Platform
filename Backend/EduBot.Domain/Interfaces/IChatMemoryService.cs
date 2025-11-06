using EduBot.Domain.Entities;

public interface IChatMemoryService
{
    Task<ChatSession> CreateSessionAsync(string title, int userId);
    Task AddMessageAsync(int sessionId, string role, string content);
    Task<List<ChatMessage>> GetMessagesAsync(int sessionId, int limit = 10);
    Task<List<ChatSession>> GetAllSessionsAsync(int userId);
    Task<bool> DeleteSessionAsync(int sessionId);
    Task<bool> RenameSessionAsync(int sessionId, string newTitle);


}
