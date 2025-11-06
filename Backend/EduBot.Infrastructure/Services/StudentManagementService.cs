using AutoMapper;
using EduBot.Application.DTOs.Student;
using EduBot.Application.Interfaces;
using EduBot.Domain.Entities;
using EduBot.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Services
{
    public class StudentManagementService : IStudentManagementService
    {
        private readonly ApplicationDbContext _context;

        public StudentManagementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentProfileDto>> GetStudentsForAdminAsync(int adminUserId)
        {
            var admin = await _context.Admins
                .Include(a => a.Faculty)
                .FirstOrDefaultAsync(a => a.UserId == adminUserId);

            if (admin == null) throw new UnauthorizedAccessException("Admin not found.");

            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Semester)
                    .ThenInclude(se => se.AcademicYear)
                        .ThenInclude(ay => ay.Faculty)
                .Where(s => s.Semester.AcademicYear.FacultyId == admin.FacultyId)
                .Select(s => new StudentProfileDto
                {
                    Id = s.Id,
                    FullName = s.User.FullName,
                    Email = s.User.Email,
                    PhoneNumber = s.User.PhoneNumber,
                    SemesterName = s.Semester.Name,
                    AcademicYearName = s.Semester.AcademicYear.Name,
                    FacultyName = s.Semester.AcademicYear.Faculty.Name,
                    IsActive = s.User.LockoutEnd == null || s.User.LockoutEnd <= DateTime.UtcNow
                })
                .ToListAsync();

            return students;
        }

        public async Task<bool> UpdateStudentStatusAsync(int adminUserId, int studentId, bool isActive)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.UserId == adminUserId);

            if (admin == null) throw new UnauthorizedAccessException("Admin not found.");

            var student = await _context.Students
                .Include(s => s.Semester)
                    .ThenInclude(se => se.AcademicYear)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == studentId &&
                    s.Semester.AcademicYear.FacultyId == admin.FacultyId);

            if (student == null) throw new UnauthorizedAccessException("Student not found in your faculty.");

            if (isActive)
            {
                student.User.LockoutEnd = null; 
            }
            else
            {
                student.User.LockoutEnd = DateTime.UtcNow.AddYears(100); 
            }

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<StudentProfileDto?> GetStudentByIdAsync(int studentId, int facultyId)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.Semester)
                    .ThenInclude(se => se.AcademicYear)
                    .ThenInclude(ay => ay.Faculty)
                .Where(s => s.Id == studentId && s.Semester.AcademicYear.FacultyId == facultyId)
                .Select(s => new StudentProfileDto
                {
                    Id = s.Id,
                    FullName = s.User.FullName,
                    Email = s.User.Email,
                    PhoneNumber = s.User.PhoneNumber,
                    SemesterName = s.Semester.Name,
                    AcademicYearName = s.Semester.AcademicYear.Name,
                    FacultyName = s.Semester.AcademicYear.Faculty.Name,
                    IsActive = s.User.LockoutEnd == null || s.User.LockoutEnd <= DateTime.UtcNow

                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteStudentAsync(int studentId, int facultyId)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Semester)
                    .ThenInclude(se => se.AcademicYear)
                .FirstOrDefaultAsync(s => s.Id == studentId && s.Semester.AcademicYear.FacultyId == facultyId);

            if (student == null) return false;

            _context.Users.Remove(student.User); 
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<StudentListDto>> SearchStudentsByNameAsync(string name, int facultyId)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.Semester)
                    .ThenInclude(se => se.AcademicYear)
                .Where(s => s.User.FullName.Contains(name) && s.Semester.AcademicYear.FacultyId == facultyId)
                .Select(s => new StudentListDto
                {
                    Id = s.Id,
                    FullName = s.User.FullName,
                    Email = s.User.Email,
                    PhoneNumber = s.User.PhoneNumber,
                    IsActive = s.User.LockoutEnd == null || s.User.LockoutEnd <= DateTime.UtcNow



                })
                .ToListAsync();
        }
    }
}
