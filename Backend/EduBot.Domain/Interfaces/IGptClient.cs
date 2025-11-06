namespace EduBot.Domain.Interfaces;

public interface IGptClient
{
    Task<string> AskAsync(List<PromptMessage> messages);
}
