using System.ComponentModel.DataAnnotations;

namespace EduBot.Application.DTOs.Student
{
    public class StudentRegistrationDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Full name must be 3:100 chars", MinimumLength =3)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "University email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Faculty is required")]
        public int FacultyId { get; set; }

        [Required(ErrorMessage = "Academic year is required")]
        public int AcademicYearId { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("Password", ErrorMessage = "Password and confirmation password do not match")]
        public string ConfirmPassword { get; set; }
    }
}
