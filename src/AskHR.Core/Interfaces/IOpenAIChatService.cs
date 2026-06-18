namespace AskHR.Core.Interfaces;

public interface IOpenAIChatService
{
    Task<string> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}
