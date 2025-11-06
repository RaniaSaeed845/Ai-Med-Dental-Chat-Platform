using EduBot.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Utils
{
    public static class QuizPromptBuilder
    {
        public static List<PromptMessage> BuildMcqPrompt(string context, int numberOfQuestions)
        {
            var promptText = $@"
            Based on the following content, generate {numberOfQuestions} multiple-choice questions.
            Each question must test understanding of the key concepts in the text.
            For each question, provide 4 options, where only one is correct.
            Indicate the correct option clearly.

            Return the result as a JSON array of objects. Each object should have the following structure:
            {{
              ""questionText"": ""The text of the question"",
              ""options"": [""Option A"", ""Option B"", ""Option C"", ""Option D""],
              ""correctOptionIndex"": 2
            }}

            Ensure the JSON is well-formed and contains no text or explanations outside the main array. Do not wrap it in triple backticks or any markdown formatting.

            ---
            CONTENT:
            {context}
            ---
        ";
            return new List<PromptMessage>
        {
            new("system", "You are an expert quiz generation assistant, skilled in creating educational content."),
            new("user", promptText)
        };
    }

        public static string CleanJsonMarkdownWrapper(string response)
        {
            if (string.IsNullOrWhiteSpace(response))
                return response;

            response = response.Trim();

            if (response.StartsWith("```"))
            {
               
                int firstNewlineIndex = response.IndexOf('\n');
                if (firstNewlineIndex != -1)
                    response = response.Substring(firstNewlineIndex + 1);

                
                if (response.EndsWith("```"))
                    response = response.Substring(0, response.Length - 3);
            }

            return response.Trim();
        }

    }
}