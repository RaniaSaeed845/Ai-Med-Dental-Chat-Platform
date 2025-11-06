using EduBot.Application.DTOs.Semester;
using EduBot.Application.Interfaces;
using EduBot.Infrastructure.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduBot.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requires authentication
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _semesterService;
        private readonly IAcademicYearService _academicYearService;

        public SemestersController(ISemesterService semesterService, IAcademicYearService academicYearService)
        {
            _semesterService = semesterService;
            _academicYearService = academicYearService;
        }

        /// <summary>
        /// Get all semesters for a specific academic year
        /// </summary>
        [HttpGet("academic-year/{academicYearId}")]
        public async Task<ActionResult<IEnumerable<SemesterDto>>> GetSemestersByAcademicYear(int academicYearId)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();

                // Verify that the academic year belongs to the user\"s faculty
                var academicYearExists = await _academicYearService.AcademicYearExistsAsync(academicYearId, facultyId);
                if (!academicYearExists)
                {
                    return NotFound(new { message = "The academic year does not exist or does not belong to your college" });
                }

                var semesters = await _semesterService.GetAllSemestersByAcademicYearIdAsync(academicYearId, facultyId);
                return Ok(semesters);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching Semesters.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get all semesters for the authenticated user\"s faculty
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SemesterDto>>> GetAllSemesters()
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var semesters = await _semesterService.GetAllSemestersByFacultyIdAsync(facultyId);
                return Ok(semesters);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching Semesters.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get a specific semester by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SemesterDto>> GetSemester(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var semester = await _semesterService.GetSemesterByIdAsync(id, facultyId);

                if (semester == null)
                {
                    return NotFound(new { message = "The semester does not exist or does not exist for your college." });
                }

                return Ok(semester);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the Semester.", details = ex.Message });
            }
        }

        /// <summary>
        /// Create a new semester for a specific academic year
        /// </summary>
        [HttpPost("academic-year/{academicYearId}")]
        public async Task<ActionResult<SemesterDto>> CreateSemester(int academicYearId, [FromBody] SemesterCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var facultyId = User.GetFacultyIdFromClaims();

                // Verify that the academic year belongs to the user\"s faculty
                var academicYearExists = await _academicYearService.AcademicYearExistsAsync(academicYearId, facultyId);
                if (!academicYearExists)
                {
                    return NotFound(new { message = "The academic year does not exist or does not belong to your faculty" });
                }

                var semester = await _semesterService.AddSemesterAsync(academicYearId, dto, facultyId);

                return CreatedAtAction(
                    nameof(GetSemester),
                    new { id = semester.Id },
                    semester);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the Semester.", details = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing semester
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<SemesterDto>> UpdateSemester(int id, [FromBody] SemesterUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var semester = await _semesterService.UpdateSemesterAsync(id, dto, facultyId);

                return Ok(semester);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the Semester.", details = ex.Message });
            }
        }

        /// <summary>
        /// Delete a semester
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSemester(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var result = await _semesterService.DeleteSemesterAsync(id, facultyId);

                if (!result)
                {
                    return NotFound(new { message = "The Semester does not exist or does not belong to your Faculty." });
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the Semester.", details = ex.Message });
            }
        }

        /// <summary>
        /// Check if a semester can be deleted
        /// </summary>
        [HttpGet("{id}/can-delete")]
        public async Task<ActionResult<bool>> CanDeleteSemester(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var canDelete = await _semesterService.CanDeleteSemesterAsync(id, facultyId);

                return Ok(new { canDelete });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking for deletion.", details = ex.Message });
            }
        }


    }
}
