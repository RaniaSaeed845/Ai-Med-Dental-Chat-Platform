using EduBot.Application.Data;
using EduBot.Application.DTOs;
using EduBot.Application.DTOs.Login;
using EduBot.Application.Interfaces;
using EduBot.Domain.Entities;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduBot.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _jwtSettings = jwtSettings.Value;

        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return Failed("Invalid credentials");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
            {
                return Failed("Invalid credentials");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var additionalClaims = new List<Claim>();

            var response = new LoginResponseDto
            {
                Success = true,
                Message = "Login successful",
                TokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                Roles = roles.ToList(),
                UserProfile = new UserProfileDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber
                }
            };

            // Fill Student info
            if (roles.Contains("STUDENT"))
            {
                var student = await _context.Students
                    .Include(s => s.Semester)
                        .ThenInclude(s => s.AcademicYear)
                            .ThenInclude(a => a.Faculty)
                    .Include(s => s.SelectedCourse)
                    .FirstOrDefaultAsync(s => s.UserId == user.Id);

                if (student != null)
                {
                    response.UserProfile.FacultyName = student.Semester.AcademicYear.Faculty.Name;
                    response.UserProfile.AcademicYearName = student.Semester.AcademicYear.Name;
                    response.UserProfile.SemesterName = student.Semester.Name;
                    response.UserProfile.SelectedCourseId = student.SelectedCourseId;
                    response.UserProfile.SelectedCourseName = student.SelectedCourse?.Name;
                }
            }

            // Fill Doctor info
            if (roles.Contains("DOCTOR"))
            {
                var doctor = await _context.Doctors
                    .Include(d => d.Faculty)
                    .FirstOrDefaultAsync(d => d.UserId == user.Id);

                if (doctor != null)
                {
                    response.UserProfile.FacultyId = doctor.FacultyId;
                    response.UserProfile.FacultyName = doctor.Faculty?.Name;
                }
            }

            // Fill Admin info and claims
            if (roles.Contains("ADMIN"))
            {
                var admin = await _context.Admins
                    .Include(a => a.Faculty)
                    .FirstOrDefaultAsync(a => a.UserId == user.Id);

                if (admin != null)
                {
                    additionalClaims.Add(new Claim("FacultyId", admin.FacultyId.ToString()));
                    response.UserProfile.FacultyId = admin.FacultyId;
                    response.UserProfile.FacultyName = admin.Faculty?.Name;
                }
            }

            var token = await GenerateJwtTokenAsync(user, roles, additionalClaims);
            response.Token = token;

            return response;
        }

        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user, IList<string> roles, List<Claim>? additionalClaims = null)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FullName", user.FullName)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (additionalClaims != null)
            {
                claims.AddRange(additionalClaims);
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private static LoginResponseDto Failed(string error) => new()
        {
            Success = false,
            Message = error,
            Errors = new List<string> { error }
        };
    }
}
