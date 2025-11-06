using EduBot.Application.DTOs.Doctor;
using EduBot.Application.DTOs.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface IDoctorService
    {
        Task<LoginResponseDto> RegisterDoctorAsync(DoctorRegistrationDto model);
        Task<IEnumerable<DoctorDto>> GetAllAsync(int adminFacultyId);
        Task<DoctorDto> GetByIdAsync(int adminFacultyId, int doctorId);
        Task<IEnumerable<DoctorDto>> SearchByNameAsync(int adminFacultyId, string name);
        Task<bool> UpdateStatusAsync(int adminFacultyId, int doctorId, bool isActive);
        Task<bool> DeleteAsync(int adminFacultyId, int doctorId);
    }

}
