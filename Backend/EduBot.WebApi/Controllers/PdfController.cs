using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly IPdfParser _pdfParser;
    private readonly ITextChunker _chunker;
    private readonly IEmbeddingGenerator _embedding;
    private readonly IChunkStorageService _chunkStorage;
    private readonly ApplicationDbContext _context;

    public PdfController(
        IPdfParser parser,
        ITextChunker chunker,
        IEmbeddingGenerator embedding,
        IChunkStorageService chunkStorage,
        ApplicationDbContext context)
    {
        _pdfParser = parser;
        _chunker = chunker;
        _embedding = embedding;
        _chunkStorage = chunkStorage;
        _context = context;
    }

    [HttpPost("upload-and-store")]
    [Authorize(Roles = "ADMIN,DOCTOR")]
    public async Task<IActionResult> UploadAndStore(
    IFormFile file,
    [FromForm] string title,
    [FromForm] int courseId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

        var course = await _context.Courses
            .Include(c => c.CourseSemesters)
                .ThenInclude(cs => cs.Semester)
                    .ThenInclude(s => s.AcademicYear)
                        .ThenInclude(ay => ay.Faculty)
            .FirstOrDefaultAsync(c => c.Id == courseId);



        if (course == null)
            return BadRequest("Invalid courseId");

        
        if (userRoles.Contains("DOCTOR"))
        {
            var doctor = await _context.Doctors
                .Include(d => d.Faculty)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return Unauthorized("Doctor not found");

            var facultyIds = course.CourseSemesters
    .Select(cs => cs.Semester.AcademicYear.FacultyId)
    .Distinct()
    .ToList();

            if (!facultyIds.Contains(doctor.FacultyId))
                return Forbid("You are not allowed to upload to a course outside your faculty.");

        }

        var existingTopic = await _context.Topics
            .Include(t => t.CourseTopics)
            .FirstOrDefaultAsync(t => t.Title == title && t.CourseTopics.Any(ct => ct.CourseId == courseId));

        Topic topic;

        if (existingTopic != null)
        {
            topic = existingTopic;
        }
        else
        {
            topic = new Topic
            {
                Title = title,
                CourseTopics = new List<CourseTopic>
        {
            new CourseTopic
            {
                CourseId = courseId
            }
        }
            };

            _context.Topics.Add(topic);
            await _context.SaveChangesAsync();
        }


        var topicId = topic.Id;

        var tempPath = Path.GetTempFileName();
        using (var stream = new FileStream(tempPath, FileMode.Create))
            await file.CopyToAsync(stream);

        try
        {
            var pages = await _pdfParser.ExtractTextPerPageAsync(tempPath);
            var chunks = new ConcurrentBag<TextChunk>();

            foreach (var (pageNumber, pageText) in pages)
            {
                var chunksText = _chunker.ChunkText(pageText, maxTokens: 1500).ToList();

                await Parallel.ForEachAsync(chunksText, new ParallelOptions { MaxDegreeOfParallelism = 4 }, async (chunk, _) =>
                {
                    try
                    {
                        var embedding = await _embedding.GenerateEmbeddingAsync(chunk);
                        if (embedding != null)
                        {
                            chunks.Add(new TextChunk
                            {
                                Content = chunk,
                                PageNumber = pageNumber,
                                EmbeddingVector = embedding,
                                TopicId = topicId
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error embedding chunk (page {pageNumber}): {ex.Message}");
                    }
                });
            }

            await _chunkStorage.StoreChunksAsync(chunks.ToList(), topicId);
            return Ok(new
            {
                success = true,
                message = $"PDF uploaded successfully with {chunks.Count} chunks.",
                saved = chunks.Count
            });

        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Storage Error: {ex.Message}");
        }
        finally
        {
            System.IO.File.Delete(tempPath);
        }
    }

}


