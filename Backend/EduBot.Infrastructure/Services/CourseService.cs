using AutoMapper;
using EduBot.Application.DTOs.Course;
using EduBot.Application.Interfaces;
using EduBot.Domain.Entities;
using EduBot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseRequest request)
        {
            var entity = _mapper.Map<Course>(request);

            // أضف الكورس
            _context.Courses.Add(entity);
            await _context.SaveChangesAsync();

            // اربط الكورس بالـ Semesters
            if (request.SemesterIds != null && request.SemesterIds.Any())
            {
                foreach (var semesterId in request.SemesterIds)
                {
                    var semester = await _context.Semesters
                        .Include(s => s.AcademicYear)
                        .ThenInclude(ay => ay.Faculty)
                        .FirstOrDefaultAsync(s => s.Id == semesterId);

                    if (semester == null)
                        throw new ArgumentException($"Semester with Id {semesterId} does not exist");

                    var link = new CourseSemester
                    {
                        CourseId = entity.Id,
                        SemesterId = semester.Id
                    };

                    _context.Set<CourseSemester>().Add(link);
                }
                await _context.SaveChangesAsync();
            }

            return await GetCourseByIdAsync(entity.Id) ?? throw new Exception("Failed to create course");
        }

        public async Task<CourseDto?> UpdateCourseAsync(UpdateCourseRequest request)
        {
            var entity = await _context.Courses
                .Include(c => c.CourseSemesters)
                .FirstOrDefaultAsync(c => c.Id == request.Id);

            if (entity == null) return null;

            // عدّل بيانات الكورس
            _mapper.Map(request, entity);
            await _context.SaveChangesAsync();

            // احذف الروابط القديمة
            var oldLinks = _context.Set<CourseSemester>().Where(cs => cs.CourseId == entity.Id);
            _context.Set<CourseSemester>().RemoveRange(oldLinks);
            await _context.SaveChangesAsync();

            
            if (request.SemesterIds != null && request.SemesterIds.Any())
            {
                foreach (var semesterId in request.SemesterIds)
                {
                    var link = new CourseSemester
                    {
                        CourseId = entity.Id,
                        SemesterId = semesterId
                    };
                    _context.Set<CourseSemester>().Add(link);
                }
                await _context.SaveChangesAsync();
            }

            return await GetCourseByIdAsync(entity.Id);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var entity = await _context.Courses
                .Include(c => c.CourseSemesters)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null) return false;

            // امسح الروابط الأول
            _context.Set<CourseSemester>().RemoveRange(entity.CourseSemesters);

            _context.Courses.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            var entity = await _context.Courses
                .Include(c => c.CourseSemesters)
                    .ThenInclude(cs => cs.Semester)
                        .ThenInclude(s => s.AcademicYear)
                            .ThenInclude(ay => ay.Faculty)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null) return null;

            return _mapper.Map<CourseDto>(entity);
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesBySemesterIdAsync(int semesterId)
        {
            var courses = await _context.Courses
                .Include(c => c.CourseSemesters)
                    .ThenInclude(cs => cs.Semester)
                        .ThenInclude(s => s.AcademicYear)
                            .ThenInclude(ay => ay.Faculty)
                .Where(c => c.CourseSemesters.Any(cs => cs.SemesterId == semesterId))
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CourseDto>>(courses, opt =>
            {
                // ✅ تمرير StudentSemesterId للـ context
                opt.Items["StudentSemesterId"] = semesterId;
            });
        }
    }
}
