using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs.Login
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public DateTime? TokenExpiration { get; set; }

        public UserProfileDto UserProfile { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
        public List<string> Errors { get; set; } = new List<string>();
    }

}
