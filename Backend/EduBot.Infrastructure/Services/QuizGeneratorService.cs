using EduBot.Application.Data;
using EduBot.Application.Interfaces;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;
using EduBot.Infrastructure.Utils;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EduBot.Infrastructure.Services
{
    public class QuizGeneratorService : IQuizGeneratorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGptClient _gptClient;

        public QuizGeneratorService(ApplicationDbContext context, IGptClient gptClient)
        {
            _context = context;
            _gptClient = gptClient;
        }

        public async Task<List<MultipleChoiceQuestion>> GenerateMcqAsync(int topicId, int numberOfQuestions)
        {
            // التأكد من وجود التوبيك
            var topic = await _context.Topics.FirstOrDefaultAsync(t => t.Id == topicId);
            if (topic == null)
                throw new ArgumentException("Invalid topicId");

            // استخراج المحتوى المرتبط بالتوبيك
            var topicContent = await _context.TextChunks
                .Where(c => c.TopicId == topicId)
                .Select(c => c.Content)
                .ToListAsync();

            if (!topicContent.Any())
                return null;

            var context = string.Join("\n\n", topicContent);
            var messages = QuizPromptBuilder.BuildMcqPrompt(context, numberOfQuestions);

            var jsonResponse = await _gptClient.AskAsync(messages);
            jsonResponse = QuizPromptBuilder.CleanJsonMarkdownWrapper(jsonResponse);

            try
            {
                var questions = JsonSerializer.Deserialize<List<MultipleChoiceQuestion>>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return questions;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Failed to deserialize JSON response: {ex.Message}");
                Console.WriteLine($"Raw response: {jsonResponse}");
                return null;
            }
        }
    }
}
