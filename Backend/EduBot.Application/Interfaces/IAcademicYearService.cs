using EduBot.Application.DTOs.AcademicYear;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface IAcademicYearService
    {
        Task<AcademicYearDto> AddAcademicYearAsync(AcademicYearCreateDto dto, int facultyId);
        Task<AcademicYearDto> UpdateAcademicYearAsync(int academicYearId, AcademicYearUpdateDto dto, int facultyId);
        Task<bool> DeleteAcademicYearAsync(int academicYearId, int facultyId);
        Task<AcademicYearDto?> GetAcademicYearByIdAsync(int academicYearId, int facultyId);
        Task<IEnumerable<AcademicYearDto>> GetAllAcademicYearsByFacultyIdAsync(int facultyId);
        Task<bool> AcademicYearExistsAsync(int academicYearId, int facultyId);
        Task<bool> CanDeleteAcademicYearAsync(int academicYearId, int facultyId);
    }
}
