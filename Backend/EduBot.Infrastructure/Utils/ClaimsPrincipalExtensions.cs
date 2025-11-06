using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Utils
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetStudentId(this ClaimsPrincipal user)
        {
            var idClaim = user.FindFirst(ClaimTypes.NameIdentifier); 
            if (idClaim == null || !int.TryParse(idClaim.Value, out int studentId))
            {
                throw new UnauthorizedAccessException("Student ID not found in token.");
            }

            return studentId;
        }

        /// <summary>
        /// Extract faculty ID from user claims
        /// </summary>
        public static int GetFacultyIdFromClaims(this ClaimsPrincipal user)
        {
            var facultyIdClaim = user.FindFirst("FacultyId")?.Value;

            if (string.IsNullOrEmpty(facultyIdClaim) || !int.TryParse(facultyIdClaim, out int facultyId))
            {
                throw new UnauthorizedAccessException("The user's Faculty cannot be determined.");
            }

            return facultyId;
        }
    }
}
