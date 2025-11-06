using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduBot.Infrastructure.Services;

public class ChatMemoryService : IChatMemoryService
{
    private readonly ApplicationDbContext _context;

    public ChatMemoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatSession> CreateSessionAsync(string title, int userId)
    {
        var session = new ChatSession
        {
            Title = title,
            ApplicationUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.ChatSessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task AddMessageAsync(int sessionId, string role, string content)
    {
        var message = new ChatMessage
        {
            SessionId = sessionId,
            Role = role,
            Content = content,
            Timestamp = DateTime.UtcNow
        };

        _context.ChatMessages.Add(message);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ChatMessage>> GetMessagesAsync(int sessionId, int limit = 10)
    {
        return await _context.ChatMessages
            .Where(m => m.SessionId == sessionId)
            .OrderByDescending(m => m.Timestamp)
            .Take(limit)
            .OrderBy(m => m.Timestamp) // Re-order chronologically
            .ToListAsync();
    }

    public async Task<List<ChatSession>> GetAllSessionsAsync(int userId)
    {
        return await _context.ChatSessions
            .Where(c => c.ApplicationUserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> DeleteSessionAsync(int sessionId)
    {
        var session = await _context.ChatSessions
            .Include(s => s.Messages)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return false;

        _context.ChatMessages.RemoveRange(session.Messages);
        _context.ChatSessions.Remove(session);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RenameSessionAsync(int sessionId, string newTitle)
    {
        var session = await _context.ChatSessions.FirstOrDefaultAsync(s => s.Id == sessionId);
        if (session == null)
            return false;

        session.Title = newTitle;
        await _context.SaveChangesAsync();
        return true;
    }
}
