using EduBot.Application.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.Interfaces
{
    public interface IStudentManagementService
    {
        Task<List<StudentProfileDto>> GetStudentsForAdminAsync(int adminUserId);
        Task<bool> UpdateStudentStatusAsync(int adminUserId, int studentId, bool isActive);
        Task<StudentProfileDto?> GetStudentByIdAsync(int studentId, int facultyId);
        Task<bool> DeleteStudentAsync(int studentId, int facultyId);
        Task<IEnumerable<StudentListDto>> SearchStudentsByNameAsync(string name, int facultyId);
    }
}
