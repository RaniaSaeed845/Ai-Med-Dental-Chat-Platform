using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;

namespace EduBot.Infrastructure.Utils;

public static class PromptBuilder
{
    public static List<PromptMessage> Build(string question, IEnumerable<string> contexts, IEnumerable<ChatMessage> history)
    {
        var messages = new List<PromptMessage>
        {
            new("system", "You are a helpful academic assistant. " +
                          "Use the provided context to answer the student's question accurately. " +
                          "If the answer is not found in the context, say you don't know. Do not make up information.")
        };

        messages.AddRange(history.OrderBy(m => m.Timestamp)
            .Select(m => new PromptMessage(m.Role, m.Content)));

        if (contexts.Any())
        {
            messages.Add(new PromptMessage("system", $"Context:\n{string.Join("\n\n---\n\n", contexts)}"));
        }

        messages.Add(new PromptMessage("user", $"Question: {question} Answer in a clear and helpful academic style:"));

        return messages;
    }

    public static List<PromptMessage> BuildWithDisclaimer(string question, IEnumerable<string> contexts, IEnumerable<ChatMessage> history)
    {
        var messages = new List<PromptMessage>();

        if (contexts.Any())
        {
            messages.Add(new PromptMessage("system", "You are a helpful academic assistant. Use the provided context to answer the student's question."));

            messages.AddRange(history.OrderBy(m => m.Timestamp)
                .Select(m => new PromptMessage(m.Role, m.Content)));

            messages.Add(new PromptMessage("system", $"Context:\n{string.Join("\n\n---\n\n", contexts)}"));

            messages.Add(new PromptMessage(
                "user",
                "The question appears to be outside the selected course. " +
                "However, based on similar content from the selected course, an approximate answer may be provided.\n\n" +
                $"Question: {question}\n\nPlease answer in a clear and helpful academic style:"
            ));
        }
        else
        {
            messages.Add(new PromptMessage("user", "No content is available for the selected course, so I cannot answer this question."));
        }

        return messages;
    }

    public static List<PromptMessage> Build(string question, IEnumerable<string> contexts)
        => Build(question, contexts, Enumerable.Empty<ChatMessage>());

    public static List<PromptMessage> BuildWithDisclaimer(string question, IEnumerable<string> contexts)
        => BuildWithDisclaimer(question, contexts, Enumerable.Empty<ChatMessage>());
}
