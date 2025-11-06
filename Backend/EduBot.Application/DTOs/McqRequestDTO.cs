using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Application.DTOs
{
    public class McqRequestDTO
    {
        public int TopicId { get; set; }
        public int NumberOfQuestions { get; set; } = 5;
    }
}
