using EduBot.Application.DTOs.Course;
using EduBot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduBot.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
        public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseRequest request)
        {
            var course = await _courseService.CreateCourseAsync(request);
            return Ok(course);
        }

        [HttpPut]
        public async Task<ActionResult<CourseDto>> UpdateCourse(UpdateCourseRequest request)
        {
            var course = await _courseService.UpdateCourseAsync(request);
            if (course == null)
            {
                return NotFound("Course not found.");
            }
            return Ok(course);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var deleted = await _courseService.DeleteCourseAsync(id);
            if (!deleted)
            {
                return NotFound("Course not found.");
            }
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourseById(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound("Course not found.");
            }
            return Ok(course);
        }

        [HttpGet("BySemester/{semesterId}")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetCoursesBySemesterId(int semesterId)
        {
            var courses = await _courseService.GetCoursesBySemesterIdAsync(semesterId);
            return Ok(courses);
        }
    }

}
