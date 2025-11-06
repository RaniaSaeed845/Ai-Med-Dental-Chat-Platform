using AutoMapper;
using EduBot.Application.DTOs.Semester;
using EduBot.Application.Interfaces;
using EduBot.Domain.Entities;
using EduBot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public SemesterService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SemesterDto> AddSemesterAsync(int academicYearId, SemesterCreateDto dto, int facultyId)
        {
            // Validate that the academic year exists and belongs to the faculty
            var academicYear = await _context.AcademicYears
                .Where(ay => ay.Id == academicYearId && ay.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (academicYear == null)
            {
                throw new ArgumentException("The academic year does not exist or does not belong to your Faculty.");
            }


            // Check if semester number already exists in the same academic year
            var existingSemester = await _context.Semesters
                .Where(s => s.AcademicYearId == academicYearId && s.Name == dto.Name)
                .FirstOrDefaultAsync();

            if (existingSemester != null)
            {
                throw new InvalidOperationException($"Semester Name. {dto.Name} Already present this Academic year");
            }

            var semester = _mapper.Map<Semester>(dto);
            semester.AcademicYearId = academicYearId;
            //semester.CreatedAt = DateTime.UtcNow;

            _context.Semesters.Add(semester);
            await _context.SaveChangesAsync();

            return await GetSemesterByIdAsync(semester.Id, facultyId);
        }

        public async Task<SemesterDto> UpdateSemesterAsync(int semesterId, SemesterUpdateDto dto, int facultyId)
        {
            var semester = await _context.Semesters
                .Include(s => s.AcademicYear)
                .Where(s => s.Id == semesterId && s.AcademicYear.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (semester == null)
            {
                throw new ArgumentException("The class does not exist or does not belong to your Faculty.");
            }


            // Check if semester number already exists in the same academic year (excluding current one)
            var existingSemester = await _context.Semesters
                .Where(s => s.AcademicYearId == semester.AcademicYearId &&
                           s.Name == dto.Name &&
                           s.Id != semesterId)
                .FirstOrDefaultAsync();

            if (existingSemester != null)
            {
                throw new InvalidOperationException($"Semester Name. {dto.Name} Already present this Academic year");
            }


            _mapper.Map(dto, semester);
            //semester.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetSemesterByIdAsync(semester.Id, facultyId);
        }

        public async Task<bool> DeleteSemesterAsync(int semesterId, int facultyId)
        {
            var semester = await _context.Semesters
                .Include(s => s.AcademicYear)
                .Where(s => s.Id == semesterId && s.AcademicYear.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (semester == null)
            {
                return false;
            }

            // Check if semester has courses
            var hasCourses = await _context.CourseSemesters
                .AnyAsync(c => c.SemesterId == semesterId);

            if (hasCourses)
            {
                throw new InvalidOperationException("The semester cannot be Deleted because it contains courses.");
            }

            _context.Semesters.Remove(semester);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<SemesterDto?> GetSemesterByIdAsync(int semesterId, int facultyId)
        {
            var semester = await _context.Semesters
                .Include(s => s.AcademicYear)
                    .ThenInclude(ay => ay.Faculty)
                .Include(s => s.CourseSemesters)
                    .ThenInclude(cs => cs.Course)
                .Where(s => s.Id == semesterId && s.AcademicYear.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (semester == null)
            {
                return null;
            }

            var dto = _mapper.Map<SemesterDto>(semester);
            dto.CoursesCount = semester.CourseSemesters?.Count ?? 0;

            return dto;
        }

        public async Task<IEnumerable<SemesterDto>> GetAllSemestersByAcademicYearIdAsync(int academicYearId, int facultyId)
        {
            var semesters = await _context.Semesters
                .Include(s => s.AcademicYear)
                .ThenInclude(ay => ay.Faculty)
                .Include(s => s.CourseSemesters)
                .ThenInclude(cs => cs.Course)
                .Where(s => s.AcademicYearId == academicYearId && s.AcademicYear.FacultyId == facultyId)
                .ToListAsync();

            var dtos = _mapper.Map<List<SemesterDto>>(semesters);

            for (int i = 0; i < semesters.Count; i++)
            {
                dtos[i].CoursesCount = semesters[i].CourseSemesters?.Count ?? 0;
            }

            return dtos;
        }

        public async Task<IEnumerable<SemesterDto>> GetAllSemestersByFacultyIdAsync(int facultyId)
        {
            var semesters = await _context.Semesters
                .Include(s => s.AcademicYear)
                .ThenInclude(ay => ay.Faculty)
                .Include(s => s.CourseSemesters)
                    .ThenInclude(cs => cs.Course)
                .Where(s => s.AcademicYear.FacultyId == facultyId)
                .ToListAsync();

            var dtos = _mapper.Map<List<SemesterDto>>(semesters);

            for (int i = 0; i < semesters.Count; i++)
            {
                dtos[i].CoursesCount = semesters[i].CourseSemesters?.Count ?? 0;
            }

            return dtos;
        }

        public async Task<bool> SemesterExistsAsync(int semesterId, int facultyId)
        {
            return await _context.Semesters
                .Include(s => s.AcademicYear)
                .AnyAsync(s => s.Id == semesterId && s.AcademicYear.FacultyId == facultyId);
        }

        public async Task<bool> CanDeleteSemesterAsync(int semesterId, int facultyId)
        {
            var semester = await _context.Semesters
                .Include(s => s.AcademicYear)
                .Where(s => s.Id == semesterId && s.AcademicYear.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (semester == null)
            {
                return false;
            }

            // Check if semester has courses
            var hasCourses = await _context.CourseSemesters
                .AnyAsync(c => c.SemesterId == semesterId);

            return !hasCourses;
        }

    }
}
