using EduBot.Application.DTOs.Course;
using EduBot.Application.DTOs.Student;
using EduBot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<StudentProfileDto>> GetStudentProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int studentId))
        {
            return Unauthorized("Invalid user token");
        }

        var profile = await _studentService.GetStudentProfileAsync(studentId);

        return profile is null
            ? NotFound("Student profile not found")
            : Ok(profile);
    }

    [HttpPost("select-course")]
    public async Task<IActionResult> SelectCourse([FromBody] SelectCourseDto model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new SelectCourseResponseDto
            {
                Success = false,
                Message = "Validation failed",
                Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
            });
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int studentId))
        {
            return Unauthorized("Invalid user token");
        }

        var result = await _studentService.SelectCourseAsync(studentId, model.CourseId);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("courses")]
    public async Task<ActionResult<CourseListResponseDto>> GetStudentCourses()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int studentId))
        {
            return Unauthorized("Invalid user token");
        }

        var result = await _studentService.GetAvailableCoursesForStudentAsync(studentId);

        return result.TotalCount == 0 && result.StudentName == "Student not found"
            ? NotFound(new { message = "Student not found" })
            : Ok(result);
    }
}
