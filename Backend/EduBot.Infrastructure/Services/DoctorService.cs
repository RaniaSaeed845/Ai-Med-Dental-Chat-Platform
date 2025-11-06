using AutoMapper;
using AutoMapper.QueryableExtensions;
using EduBot.Application.DTOs;
using EduBot.Application.DTOs.Doctor;
using EduBot.Application.DTOs.Login;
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
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public DoctorService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<LoginResponseDto> RegisterDoctorAsync(DoctorRegistrationDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Doctor registration failed",
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };
            }

            await _userManager.AddToRoleAsync(user, "DOCTOR");

            var doctor = _mapper.Map<Doctor>(model);
            doctor.UserId = user.Id;

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            var facultyName = _context.Faculties
                .FirstOrDefault(f => f.Id == doctor.FacultyId)?.Name;

            var userProfile = _mapper.Map<UserProfileDto>((user, doctor));
            userProfile.FacultyName = facultyName;

            return new LoginResponseDto
            {
                Success = true,
                Message = "Doctor registered successfully",
                UserProfile = userProfile
            };
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(int adminFacultyId)
        {
            return await _context.Doctors
                .Where(d => d.FacultyId == adminFacultyId)
                .ProjectTo<DoctorDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<DoctorDto> GetByIdAsync(int adminFacultyId, int doctorId)
        {
            var doctor = await _context.Doctors
                .Where(d => d.FacultyId == adminFacultyId && d.UserId == doctorId)
                .ProjectTo<DoctorDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return doctor;
        }

        public async Task<IEnumerable<DoctorDto>> SearchByNameAsync(int adminFacultyId, string name)
        {
            return await _context.Doctors
                .Where(d => d.FacultyId == adminFacultyId && d.User.FullName.Contains(name))
                .ProjectTo<DoctorDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(int adminFacultyId, int doctorId, bool isActive)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.FacultyId == adminFacultyId && d.UserId == doctorId);

            if (doctor == null) return false;

            if (isActive)
                doctor.User.LockoutEnd = null;
            else
                doctor.User.LockoutEnd = DateTimeOffset.MaxValue;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int adminFacultyId, int doctorId)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.FacultyId == adminFacultyId && d.UserId == doctorId);

            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _userManager.DeleteAsync(doctor.User);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
