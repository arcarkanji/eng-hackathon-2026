namespace AskHR.Infrastructure.Services;

using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class TranslationService : ITranslationService
{
    private readonly IOpenAIChatService _chatService;

    public TranslationService(IOpenAIChatService chatService) => _chatService = chatService;

    public async Task<TranslateAnswerResponse> TranslateAsync(
        TranslateAnswerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!SupportedLanguages.IsSupported(request.TargetLanguage))
        {
            return new TranslateAnswerResponse(AppConstants.UnsupportedLanguageMessage, request.TargetLanguage);
        }

        var systemPrompt = """
            You translate HR answers faithfully.
            Do not add, remove, or infer information.
            Return only the translated text in the requested language.
            """;

        var userPrompt = $"""
            Target language ISO code: {request.TargetLanguage}
            Text:
            {request.Text}
            """;

        var translated = await _chatService.CompleteAsync(systemPrompt, userPrompt, cancellationToken);
        return new TranslateAnswerResponse(translated.Trim(), request.TargetLanguage);
    }
}
