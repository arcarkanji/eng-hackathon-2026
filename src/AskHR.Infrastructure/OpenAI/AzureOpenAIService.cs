namespace AskHR.Infrastructure.AzureOpenAI;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

public sealed class AzureOpenAIService : IEmbeddingService, IOpenAIChatService
{
    private readonly AzureOpenAIClient _client;
    private readonly AzureOpenAIOptions _options;

    public AzureOpenAIService(IOptions<AzureOpenAIOptions> options)
    {
        _options = options.Value;
        _client = new AzureOpenAIClient(
            new Uri(_options.Endpoint),
            new AzureKeyCredential(_options.ApiKey));
    }

    public async Task<float[]> CreateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var embeddingClient = _client.GetEmbeddingClient(_options.EmbeddingDeployment);
        var response = await embeddingClient.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);
        return response.Value.ToFloats().ToArray();
    }

    public async Task<string> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var chatClient = _client.GetChatClient(_options.ChatDeployment);
        var completion = await chatClient.CompleteChatAsync(
            [
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            ],
            new ChatCompletionOptions
            {
                Temperature = 0.1f
            },
            cancellationToken);

        return completion.Value.Content[0].Text;
    }
}
