using EduBot.Application.Data;
using EduBot.Application.DTOs;
using EduBot.Application.Interfaces;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly IQuizGeneratorService _quizGenerator;
        private readonly ApplicationDbContext _context;

        public QuizController(IQuizGeneratorService quizGeneratorService, ApplicationDbContext context)
        {
            _quizGenerator = quizGeneratorService;
            _context = context;
        }
        [Authorize(Roles = "DOCTOR,ADMIN")]
        [HttpPost("generate-mcq")]
        public async Task<IActionResult> GenerateMcq([FromBody] McqRequestDTO request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            // Get topic with related course and semester/faculty data
            var topic = await _context.Topics
                .Include(t => t.CourseTopics)
                    .ThenInclude(ct => ct.Course)
                        .ThenInclude(c => c.CourseSemesters) // نجيب السيمسترات المرتبطة بالكورس
                            .ThenInclude(cs => cs.Semester)
                                .ThenInclude(s => s.AcademicYear)
                                    .ThenInclude(ay => ay.Faculty)
                .FirstOrDefaultAsync(t => t.Id == request.TopicId);

            if (topic == null)
                return BadRequest("Invalid topic ID.");

            var relatedCourse = topic.CourseTopics
                .Select(ct => ct.Course)
                .FirstOrDefault();

            if (relatedCourse == null)
                return BadRequest("This topic is not linked to any course.");

            if (roles.Contains("DOCTOR"))
            {
                var doctor = await _context.Doctors
                    .Include(d => d.Faculty)
                    .FirstOrDefaultAsync(d => d.UserId == userId);

                if (doctor == null)
                    return Unauthorized("Doctor not found");

                // نتأكد إن الدكتور ينتمي لنفس الكلية بتاعة أي سيمستر مرتبط بالكورس
                var isSameFaculty = relatedCourse.CourseSemesters
                    .Any(cs => cs.Semester.AcademicYear.FacultyId == doctor.FacultyId);

                if (!isSameFaculty)
                    return Forbid("You are not allowed to access this topic.");
            }

            // 👇 باقي الكود زي ما هو
            var questions = await _quizGenerator.GenerateMcqAsync(request.TopicId, request.NumberOfQuestions);

            if (questions == null || !questions.Any())
                return BadRequest("Could not generate questions. The topic might be empty or an error occurred.");

            var result = questions.Select(q => new MultipleChoiceQuestion
            {
                QuestionText = q.QuestionText,
                Options = q.Options,
                CorrectOptionIndex = q.CorrectOptionIndex,
                CorrectAnswer = q.Options[q.CorrectOptionIndex]
            }).ToList();

            return Ok(result);
        }

    }    
}