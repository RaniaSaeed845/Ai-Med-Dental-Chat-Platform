using EduBot.Application.DTOs;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Services;
using EduBot.Infrastructure.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatMemoryService _chatMemory;

    public ChatController(IChatMemoryService chatMemory)
    {
        _chatMemory = chatMemory;
    }

    [HttpPost("session")]
    public async Task<IActionResult> CreateSession([FromBody] string? title)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var session = await _chatMemory.CreateSessionAsync(title ?? $"Session {DateTime.UtcNow:yyyyMMdd-HHmmss}", userId);
        return Ok(new
        {
            sessionId = session.Id,
            session.Title,
            session.CreatedAt
        });
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetAllSessions()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var sessions = await _chatMemory.GetAllSessionsAsync(userId);

        var result = sessions.Select(s => new
        {
            s.Id,
            s.Title,
            s.CreatedAt
        });

        return Ok(result);
    }

    [HttpDelete("session/{sessionId}")]
    public async Task<IActionResult> DeleteSession(int sessionId)
    {
        var deleted = await _chatMemory.DeleteSessionAsync(sessionId);
        if (!deleted)
            return NotFound("Session not found");

        return Ok("Session deleted");
    }

    [HttpGet("session/{sessionId}/messages")]
    public async Task<IActionResult> GetMessages(int sessionId, [FromQuery] int limit = 20)
    {
        var messages = await _chatMemory.GetMessagesAsync(sessionId, limit);

        if (messages == null || !messages.Any())
            return NotFound("No messages found for this session.");

        var result = messages.Select(m => new
        {
            m.Role,
            m.Content,
            m.Timestamp
        });

        return Ok(result);
    }

    [HttpPut("sessions/{id}/rename")]
    public async Task<IActionResult> RenameSession(int id, [FromBody] RenameSessionDto dto)
    {
        var success = await _chatMemory.RenameSessionAsync(id, dto.NewTitle);
        if (!success)
            return NotFound(new { Message = "Session not found" });

        return NoContent();
    }
}
