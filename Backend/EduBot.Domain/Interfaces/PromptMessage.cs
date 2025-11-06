using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Domain.Interfaces
{
    public class PromptMessage
    {
        public string Role { get; }
        public string Content { get; }

        public PromptMessage(string role, string content)
        {
            Role = role;
            Content = content;
        }
    }

}
