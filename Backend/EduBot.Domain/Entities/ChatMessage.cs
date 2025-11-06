namespace EduBot.Domain.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; } 
        public int SessionId { get; set; }
        public ChatSession Session { get; set; } = default!;

        public string Role { get; set; } = "user"; // "user" or "assistant"
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}