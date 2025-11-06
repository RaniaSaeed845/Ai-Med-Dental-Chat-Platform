using AutoMapper;
using EduBot.Application.DTOs.AcademicYear;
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
    public class AcademicYearService : IAcademicYearService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AcademicYearService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AcademicYearDto> AddAcademicYearAsync(AcademicYearCreateDto dto, int facultyId)
        {
            // Validate that the faculty exists
            var faculty = await _context.Faculties.FindAsync(facultyId);
            if (faculty == null)
            {
                throw new ArgumentException("Faculty does not exist", nameof(facultyId));
            }


            var academicYear = _mapper.Map<AcademicYear>(dto);
            academicYear.FacultyId = facultyId;


            _context.AcademicYears.Add(academicYear);
            await _context.SaveChangesAsync();

            return await GetAcademicYearByIdAsync(academicYear.Id, facultyId);
        }

        public async Task<AcademicYearDto> UpdateAcademicYearAsync(int academicYearId, AcademicYearUpdateDto dto, int facultyId)
        {
            var academicYear = await _context.AcademicYears
                .Where(ay => ay.Id == academicYearId && ay.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (academicYear == null)
            {
                throw new ArgumentException("The academic year does not exist or does not belong to your Faculty.");
            }


            _mapper.Map(dto, academicYear);


            await _context.SaveChangesAsync();

            return await GetAcademicYearByIdAsync(academicYear.Id, facultyId);
        }

        public async Task<bool> DeleteAcademicYearAsync(int academicYearId, int facultyId)
        {
            var academicYear = await _context.AcademicYears
                .Where(ay => ay.Id == academicYearId && ay.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (academicYear == null)
            {
                return false;
            }

            // Check if academic year has semesters
            var hasSemesters = await _context.Semesters
                .AnyAsync(s => s.AcademicYearId == academicYearId);

            if (hasSemesters)
            {
                throw new InvalidOperationException("The academic year cannot be deleted because it contains semesters.");
            }

            _context.AcademicYears.Remove(academicYear);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AcademicYearDto?> GetAcademicYearByIdAsync(int academicYearId, int facultyId)
        {
            var academicYear = await _context.AcademicYears
                .Include(ay => ay.Faculty)
                .Include(ay => ay.Semesters)
                .Where(ay => ay.Id == academicYearId && ay.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (academicYear == null)
            {
                return null;
            }

            var dto = _mapper.Map<AcademicYearDto>(academicYear);
            dto.SemestersCount = academicYear.Semesters?.Count ?? 0;

            return dto;
        }

        public async Task<IEnumerable<AcademicYearDto>> GetAllAcademicYearsByFacultyIdAsync(int facultyId)
        {
            var academicYears = await _context.AcademicYears
                .Include(ay => ay.Faculty)
                .Include(ay => ay.Semesters)
                .Where(ay => ay.FacultyId == facultyId)
                .ToListAsync();

            var dtos = _mapper.Map<List<AcademicYearDto>>(academicYears);

            for (int i = 0; i < academicYears.Count; i++)
            {
                dtos[i].SemestersCount = academicYears[i].Semesters?.Count ?? 0;
            }

            return dtos;
        }

        public async Task<bool> AcademicYearExistsAsync(int academicYearId, int facultyId)
        {
            return await _context.AcademicYears
                .AnyAsync(ay => ay.Id == academicYearId && ay.FacultyId == facultyId);
        }

        public async Task<bool> CanDeleteAcademicYearAsync(int academicYearId, int facultyId)
        {
            var academicYear = await _context.AcademicYears
                .Where(ay => ay.Id == academicYearId && ay.FacultyId == facultyId)
                .FirstOrDefaultAsync();

            if (academicYear == null)
            {
                return false;
            }

            // Check if academic year has semesters
            var hasSemesters = await _context.Semesters
                .AnyAsync(s => s.AcademicYearId == academicYearId);

            return !hasSemesters;
        }
    }
}
