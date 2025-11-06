using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Utils;

public class RagEngine
{
    private readonly ISemanticSearchService _searchService;
    private readonly IGptClient _gptClient;
    private readonly IChatMemoryService _chatMemory;

    public RagEngine(
        ISemanticSearchService searchService,
        IGptClient gptClient,
        IChatMemoryService chatMemory)
    {
        _searchService = searchService;
        _gptClient = gptClient;
        _chatMemory = chatMemory;
    }

    public async Task<(string answer, List<TextChunk> context, bool isInCourse)> AskAsync(string question, int sessionId, int userId, int topN = 3)
    {
        var history = await _chatMemory.GetMessagesAsync(sessionId);

        var topChunksWithScores = await _searchService.SearchWithScoreAsync(question, userId, topN);
        var topChunks = topChunksWithScores.Select(x => x.Chunk).ToList();
        var contextText = topChunks.Select(c => c.Content);
        var maxScore = topChunksWithScores.Any() ? topChunksWithScores.Max(x => x.Score) : 0;

        bool isInCourse = maxScore >= 0.4;
        List<PromptMessage> messages;

        messages = isInCourse
            ? PromptBuilder.Build(question, contextText, history)
            : PromptBuilder.BuildWithDisclaimer(question, contextText, history);

        var finalAnswer = await _gptClient.AskAsync(messages);

        await _chatMemory.AddMessageAsync(sessionId, "user", question);
        await _chatMemory.AddMessageAsync(sessionId, "assistant", finalAnswer);

        return (finalAnswer, topChunks, isInCourse);
    }

}
