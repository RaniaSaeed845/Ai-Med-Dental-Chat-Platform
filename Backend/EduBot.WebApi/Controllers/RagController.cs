using EduBot.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagController : ControllerBase
{
    private readonly RagEngine _rag;

    public RagController(RagEngine rag)
    {
        _rag = rag;
    }

    [Authorize]
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromQuery] int sessionId, [FromBody] string question)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
            return Unauthorized("Invalid user token");

        var (answer, context, _) = await _rag.AskAsync(question, sessionId, userId);

        return Ok(new
        {
            answer,
            context = context.Select(c => new
            {
                c.PageNumber,
                c.TopicId
            })
        });
    }



}
