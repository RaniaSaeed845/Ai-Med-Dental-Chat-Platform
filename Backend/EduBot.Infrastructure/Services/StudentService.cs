using EduBot.Application.Data;
using EduBot.Application.DTOs;
using EduBot.Application.DTOs.AcademicYear;
using EduBot.Application.DTOs.Course;
using EduBot.Application.DTOs.Login;
using EduBot.Application.DTOs.Semester;
using EduBot.Application.DTOs.Student;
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

namespace EduBot.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly JwtSettings _jwtSettings;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public StudentService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext context,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _context = context;
        _jwtSettings = jwtSettings.Value;
        _signInManager = signInManager;
    }

    public async Task<StudentRegistrationResponseDto> RegisterStudentAsync(StudentRegistrationDto model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Student");

            var student = new Student
            {
                UserId = user.Id,
                SemesterId = model.SemesterId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return new StudentRegistrationResponseDto
            {
                Success = true,
                Message = "Student registered successfully",
                StudentId = user.Id
            };
        }

        return new StudentRegistrationResponseDto
        {
            Success = false,
            Message = "Student registration failed",
            Errors = result.Errors.Select(e => e.Description).ToList()
        };
    }

    public async Task<IEnumerable<FacultyDto>> GetFacultiesAsync()
    {
        return await _context.Faculties
            .Select(f => new FacultyDto { Id = f.Id, Name = f.Name })
            .ToListAsync();
    }

    public async Task<IEnumerable<AcademicYearDto>> GetAcademicYearsByFacultyAsync(int facultyId)
    {
        return await _context.AcademicYears
            .Where(ay => ay.FacultyId == facultyId)
            .Select(ay => new AcademicYearDto { Id = ay.Id, Name = ay.Name, FacultyId = ay.FacultyId })
            .ToListAsync();
    }

    public async Task<IEnumerable<SemesterDto>> GetSemestersByAcademicYearAsync(int academicYearId)
    {
        return await _context.Semesters
            .Where(s => s.AcademicYearId == academicYearId)
            .Select(s => new SemesterDto { Id = s.Id, Name = s.Name, AcademicYearId = s.AcademicYearId })
            .ToListAsync();
    }

    public async Task<CourseListResponseDto> GetAvailableCoursesForStudentAsync(int studentId)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Semester)
                .ThenInclude(s => s.AcademicYear)
                    .ThenInclude(ay => ay.Faculty)
            .FirstOrDefaultAsync(s => s.UserId == studentId);

        if (student == null)
        {
            return new CourseListResponseDto
            {
                Courses = new List<CourseDto>(),
                TotalCount = 0,
                StudentName = "Student not found",
                CurrentSemester = "",
                CurrentAcademicYear = "",
                CurrentFaculty = ""
            };
        }

var courses = await _context.CourseSemesters
    .Include(cs => cs.Course)
    .ThenInclude(c => c.CourseSemesters)
    .Where(cs => cs.SemesterId == student.SemesterId)
    .Select(cs => new CourseDto
    {
        Id = cs.Course.Id,
        Name = cs.Course.Name,
        SemesterId = cs.SemesterId,
        SemesterName = cs.Semester.Name,
        AcademicYearId = cs.Semester.AcademicYear.Id,
        AcademicYearName = cs.Semester.AcademicYear.Name,
        FacultyId = cs.Semester.AcademicYear.Faculty.Id,
        FacultyName = cs.Semester.AcademicYear.Faculty.Name
    })
    .ToListAsync();


        return new CourseListResponseDto
        {
            Courses = courses,
            TotalCount = courses.Count,
            StudentName = student.User.FullName,
            CurrentSemester = student.Semester.Name,
            CurrentAcademicYear = student.Semester.AcademicYear.Name,
            CurrentFaculty = student.Semester.AcademicYear.Faculty.Name
        };
    }

    public async Task<SelectCourseResponseDto> SelectCourseAsync(int studentId, int courseId)
    {
        try
        {
            Console.WriteLine($"StudentId from token: {studentId}");
            Console.WriteLine($"CourseId requested: {courseId}");

            var student = await _context.Students
                .Include(s => s.Semester)
                .FirstOrDefaultAsync(s => s.UserId == studentId);

            Console.WriteLine($"Student.SemesterId: {student?.SemesterId}");

            if (student == null)
            {
                return new SelectCourseResponseDto
                {
                    Success = false,
                    Message = "Student not found",
                    Errors = new List<string> { "Student not found" }
                };
            }

            // التحقق إن الكورس مرتبط بالترم بتاع الطالب
            var course = await _context.Courses
                .Include(c => c.CourseSemesters)
                .FirstOrDefaultAsync(c =>
                    c.Id == courseId &&
                    c.CourseSemesters.Any(cs => cs.SemesterId == student.SemesterId));

            if (course == null)
            {
                return new SelectCourseResponseDto
                {
                    Success = false,
                    Message = "Invalid course selection for your semester",
                    Errors = new List<string> { "The selected course is not available for your semester" }
                };
            }


            student.SelectedCourseId = courseId;
            await _context.SaveChangesAsync();

            return new SelectCourseResponseDto
            {
                Success = true,
                Message = "Course selection updated successfully"
            };

        }
        catch (Exception ex)
        {
            return new SelectCourseResponseDto
            {
                Success = false,
                Message = "An error occurred while selecting the course",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task<StudentProfileDto> GetStudentProfileAsync(int studentId)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Semester)
                .ThenInclude(s => s.AcademicYear)
                    .ThenInclude(ay => ay.Faculty)
            .Include(s => s.SelectedCourse)
            .FirstOrDefaultAsync(s => s.UserId == studentId);

        return student == null ? null : new StudentProfileDto
        {
            Id = student.User.Id,
            FullName = student.User.FullName,
            Email = student.User.Email,
            PhoneNumber = student.User.PhoneNumber,
            FacultyName = student.Semester.AcademicYear.Faculty.Name,
            AcademicYearName = student.Semester.AcademicYear.Name,
            SemesterName = student.Semester.Name,
            SelectedCourseId = student.SelectedCourseId,
            SelectedCourseName = student.SelectedCourse?.Name
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto model)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Errors = new List<string> { "Invalid credentials" }
                };
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Errors = new List<string> { "Invalid credentials" }
                };
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = await GenerateJwtTokenAsync(user);
            var tokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);

            UserProfileDto userProfile = new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            // فقط لو المستخدم طالب، نضيف بيانات إضافية للبروفايل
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
                    userProfile.FacultyName = student.Semester.AcademicYear.Faculty.Name;
                    userProfile.AcademicYearName = student.Semester.AcademicYear.Name;
                    userProfile.SemesterName = student.Semester.Name;
                    userProfile.SelectedCourseId = student.SelectedCourseId;
                    userProfile.SelectedCourseName = student.SelectedCourse?.Name;
                }
            }

            return new LoginResponseDto
            {
                Success = true,
                Message = "Login successful",
                Token = token,
                TokenExpiration = tokenExpiration,
                UserProfile = userProfile,
                Roles = roles.ToList()
            };
        }
        catch (Exception ex)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "An error occurred during login",
                Errors = new List<string> { ex.Message }
            };
        }
    }



    private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

        var roles = await _userManager.GetRolesAsync(user);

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
}
