namespace AskHR.Infrastructure.Services;

using AskHR.Core.Services;
using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class LanguageDetectionService : ILanguageDetectionService
{
    private readonly IOpenAIChatService _chatService;
    private readonly LanguageCountryMapper _mapper;

    public LanguageDetectionService(IOpenAIChatService chatService, LanguageCountryMapper mapper)
    {
        _chatService = chatService;
        _mapper = mapper;
    }

    public async Task<LanguageDetectionResult> DetectAsync(string text, CancellationToken cancellationToken = default)
    {
        var prompt = $"""
            Detect the language of the following HR question.
            Reply with exactly one ISO 639-1 code: en, sr, or sq.
            Treat Serbian written in Latin or Cyrillic script as sr.
            If the language is not English, Serbian, or Albanian, reply with: unsupported

            Question:
            {text}
            """;

        var raw = (await _chatService.CompleteAsync(
            "You are a language detector. Reply with only the requested code.",
            prompt,
            cancellationToken)).Trim().ToLowerInvariant();

        if (raw is "unsupported" or "none" or "unknown")
        {
            return new LanguageDetectionResult("unsupported", string.Empty, false);
        }

        var language = raw.Split([' ', '\n', '\r', ',', '.'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? raw;
        if (!SupportedLanguages.IsSupported(language))
        {
            return new LanguageDetectionResult(language, string.Empty, false);
        }

        var country = _mapper.GetCountryForLanguage(language) ?? string.Empty;
        return new LanguageDetectionResult(language, country, true);
    }
}
