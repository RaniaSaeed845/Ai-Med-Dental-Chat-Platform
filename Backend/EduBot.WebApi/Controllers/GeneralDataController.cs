using EduBot.Application.DTOs;
using EduBot.Application.DTOs.AcademicYear;
using EduBot.Application.DTOs.Semester;
using EduBot.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduBot.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GeneralDataController : ControllerBase
{
    private readonly IStudentService _studentService;

    public GeneralDataController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet("faculties")]
    public async Task<ActionResult<IEnumerable<FacultyDto>>> GetFaculties()
    {
        var faculties = await _studentService.GetFacultiesAsync();
        return Ok(faculties);
    }

    [HttpGet("academic-years/{facultyId}")]
    public async Task<ActionResult<IEnumerable<AcademicYearDto>>> GetAcademicYears(int facultyId)
    {
        var academicYears = await _studentService.GetAcademicYearsByFacultyAsync(facultyId);
        return Ok(academicYears);
    }

    [HttpGet("semesters/{academicYearId}")]
    public async Task<ActionResult<IEnumerable<SemesterDto>>> GetSemesters(int academicYearId)
    {
        var semesters = await _studentService.GetSemestersByAcademicYearAsync(academicYearId);
        return Ok(semesters);
    }
}
