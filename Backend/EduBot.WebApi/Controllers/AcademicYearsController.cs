using EduBot.Application.DTOs.AcademicYear;
using EduBot.Application.Interfaces;
using EduBot.Infrastructure.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduBot.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AcademicYearsController : ControllerBase
    {
        private readonly IAcademicYearService _academicYearService;

        public AcademicYearsController(IAcademicYearService academicYearService)
        {

            _academicYearService = academicYearService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AcademicYearDto>>> GetAcademicYears()
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var academicYears = await _academicYearService.GetAllAcademicYearsByFacultyIdAsync(facultyId);
                return Ok(academicYears);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving academic years.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AcademicYearDto>> GetAcademicYear(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var academicYear = await _academicYearService.GetAcademicYearByIdAsync(id, facultyId);

                if (academicYear == null)
                {
                    return NotFound(new { message = "Academic year not found or does not belong to your faculty." });
                }

                return Ok(academicYear);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the academic year.", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<AcademicYearDto>> CreateAcademicYear([FromBody] AcademicYearCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var academicYear = await _academicYearService.AddAcademicYearAsync(dto, facultyId);

                return CreatedAtAction(
                    nameof(GetAcademicYear),
                    new { id = academicYear.Id },
                    academicYear);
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
                return StatusCode(500, new { message = "An error occurred while creating the academic year.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AcademicYearDto>> UpdateAcademicYear(int id, [FromBody] AcademicYearUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var academicYear = await _academicYearService.UpdateAcademicYearAsync(id, dto, facultyId);

                return Ok(academicYear);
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
                return StatusCode(500, new { message = "An error occurred while updating the academic year.", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAcademicYear(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var result = await _academicYearService.DeleteAcademicYearAsync(id, facultyId);

                if (!result)
                {
                    return NotFound(new { message = "Academic year not found or does not belong to your faculty." });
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
                return StatusCode(500, new { message = "An error occurred while deleting the academic year.", details = ex.Message });
            }
        }

        [HttpGet("{id}/can-delete")]
        public async Task<ActionResult<bool>> CanDeleteAcademicYear(int id)
        {
            try
            {
                var facultyId = User.GetFacultyIdFromClaims();
                var canDelete = await _academicYearService.CanDeleteAcademicYearAsync(id, facultyId);

                return Ok(new { canDelete });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking if the academic year can be deleted.", details = ex.Message });
            }
        }
    }
}
