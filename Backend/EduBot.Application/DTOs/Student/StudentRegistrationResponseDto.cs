namespace EduBot.Application.DTOs.Student
{
    public class StudentRegistrationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? StudentId { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
