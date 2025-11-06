using EduBot.Application.DTOs.Semester;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface ISemesterService
    {
        Task<SemesterDto> AddSemesterAsync(int academicYearId, SemesterCreateDto dto, int facultyId);
        Task<SemesterDto> UpdateSemesterAsync(int semesterId, SemesterUpdateDto dto, int facultyId);
        Task<bool> DeleteSemesterAsync(int semesterId, int facultyId);
        Task<SemesterDto?> GetSemesterByIdAsync(int semesterId, int facultyId);
        Task<IEnumerable<SemesterDto>> GetAllSemestersByAcademicYearIdAsync(int academicYearId, int facultyId);
        Task<IEnumerable<SemesterDto>> GetAllSemestersByFacultyIdAsync(int facultyId);
        Task<bool> SemesterExistsAsync(int semesterId, int facultyId);
        Task<bool> CanDeleteSemesterAsync(int semesterId, int facultyId);
    }
}
