using EduBot.Application.DTOs.Doctor;
using EduBot.Application.Interfaces;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "DOCTOR, ADMIN")]
public class DoctorController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IDoctorService _doctorService;

    public DoctorController(ApplicationDbContext context, IDoctorService doctorService)
    {
        _context = context;
        _doctorService = doctorService;
    }


    [HttpGet("profile")]
    public async Task<IActionResult> GetDoctorProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var doctor = await _context.Doctors
            .Include(d => d.Faculty)
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
            return NotFound("Doctor not found");

        return Ok(new
        {
            doctor.Id,
            doctor.UserId,
            FullName = doctor.User.FullName,
            Email = doctor.User.Email,
            doctor.FacultyId,
            FacultyName = doctor.Faculty.Name
        });
    }


    [HttpGet("available-courses")]
    public async Task<IActionResult> GetAvailableCourses()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
            return NotFound("Doctor not found");

        var courses = await _context.Courses
            .Include(c => c.CourseSemesters)
                .ThenInclude(cs => cs.Semester)
                    .ThenInclude(s => s.AcademicYear)
            .Where(c => c.CourseSemesters.Any(cs => cs.Semester.AcademicYear.FacultyId == doctor.FacultyId))
            .SelectMany(c => c.CourseSemesters.Select(cs => new
            {
                c.Id,
                c.Name,
                Semester = cs.Semester.Name,
                AcademicYear = cs.Semester.AcademicYear.Name
            }))
            .ToListAsync();


        return Ok(courses);
    }

    [HttpPost("select-course")]
    [Authorize(Roles = "DOCTOR")]
    public async Task<IActionResult> SelectCourse([FromBody] int courseId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var doctor = await _context.Doctors
            .Include(d => d.Faculty)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
            return NotFound("Doctor not found");

        var course = await _context.Courses
            .Include(c => c.CourseSemesters)
                .ThenInclude(cs => cs.Semester)
                    .ThenInclude(s => s.AcademicYear)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
            return BadRequest("Invalid course ID.");

        var facultyIds = course.CourseSemesters
            .Select(cs => cs.Semester.AcademicYear.FacultyId)
            .Distinct()
            .ToList();

        if (!facultyIds.Contains(doctor.FacultyId))
            return Forbid("Course not in your faculty.");


        doctor.SelectedCourseId = courseId;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Course selected successfully",
            CourseId = course.Id,
            CourseName = course.Name
        });
    }


    [HttpGet("profile-with-course/{courseId}")]
    public async Task<IActionResult> GetDoctorProfileWithCourse(int courseId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var doctor = await _context.Doctors
            .Include(d => d.Faculty)
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
            return NotFound("Doctor not found");

        var course = await _context.Courses
            .Include(c => c.CourseSemesters)
                .ThenInclude(cs => cs.Semester)
                    .ThenInclude(s => s.AcademicYear)
                        .ThenInclude(a => a.Faculty)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
            return BadRequest("Course not found");

        if (!course.CourseSemesters.Any(cs => cs.Semester.AcademicYear.FacultyId == doctor.FacultyId))
            return BadRequest("Course not available for your faculty");


        return Ok(new
        {
            Doctor = new
            {
                doctor.Id,
                doctor.UserId,
                FullName = doctor.User.FullName,
                Email = doctor.User.Email,
                doctor.FacultyId,
                FacultyName = doctor.Faculty.Name
            },
            Course = new
            {
                course.Id,
                course.Name,
                Semesters = course.CourseSemesters.Select(cs => new
                {
                    cs.Semester.Id,
                    cs.Semester.Name,
                    AcademicYear = cs.Semester.AcademicYear.Name,
                    FacultyName = cs.Semester.AcademicYear.Faculty.Name
                })
            }

        });
    }


    [HttpGet("topics/{courseId}")]
    public async Task<IActionResult> GetTopicsByCourse(int courseId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
            return NotFound("Doctor not found");

        var course = await _context.Courses
            .Include(c => c.CourseSemesters)
                .ThenInclude(cs => cs.Semester)
                    .ThenInclude(s => s.AcademicYear)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
            return BadRequest("Course not found");

        if (!course.CourseSemesters.Any(cs => cs.Semester.AcademicYear.FacultyId == doctor.FacultyId))
            return BadRequest("You don't have access to this course");


        var topics = await _context.Topics
            .Where(t => t.CourseTopics.Any(ct => ct.CourseId == courseId))
            .Select(t => new
            {
                t.Id,
                t.Title
            })
            .ToListAsync();


        return Ok(topics);
    }

    private int GetAdminFacultyId()
    {
        int.TryParse(User.FindFirstValue("FacultyId"), out int adminId);
        return adminId;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _doctorService.GetAllAsync(GetAdminFacultyId());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _doctorService.GetByIdAsync(GetAdminFacultyId(), id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchByName([FromQuery] string name)
    {
        var result = await _doctorService.SearchByNameAsync(GetAdminFacultyId(), name);
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateDoctorStatusRequest request)
    {
        var success = await _doctorService.UpdateStatusAsync(GetAdminFacultyId(), id, request.IsActive);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _doctorService.DeleteAsync(GetAdminFacultyId(), id);
        if (!success) return NotFound();
        return NoContent();
    }

}
