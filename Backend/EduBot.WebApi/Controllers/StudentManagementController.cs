using EduBot.Application.DTOs.Student;
using EduBot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduBot.WebApi.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentManagementController : ControllerBase
    {
        private readonly IStudentManagementService _studentService;

        public StudentManagementController(IStudentManagementService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var adminUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var students = await _studentService.GetStudentsForAdminAsync(adminUserId);
            return Ok(students);
        }

        [HttpPut("{studentId}/status")]
        public async Task<IActionResult> UpdateStudentStatus(int studentId, [FromBody] UpdateStudentStatusRequestDto request)
        {
            var adminUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var result = await _studentService.UpdateStudentStatusAsync(adminUserId, studentId, request.IsActive);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id, GetAdminFacultyId());
            if (student == null) return NotFound();
            return Ok(student);
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id, GetAdminFacultyId());
            if (!result) return NotFound();
            return NoContent();
        }

        // GET: api/students/search?name=ahmed
        [HttpGet("search")]
        public async Task<IActionResult> SearchStudentsByName([FromQuery] string name)
        {
            var students = await _studentService.SearchStudentsByNameAsync(name, GetAdminFacultyId());
            return Ok(students);
        }

        private int GetAdminFacultyId()
        {
            int.TryParse(User.FindFirstValue("FacultyId"), out int adminId);
            return adminId;
        }
    }
}
