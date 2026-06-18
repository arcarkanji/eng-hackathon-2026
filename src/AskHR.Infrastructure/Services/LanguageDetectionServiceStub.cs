namespace AskHR.Infrastructure.Services;

using AskHR.Core.Services;
using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class LanguageDetectionServiceStub : ILanguageDetectionService
{
    private readonly LanguageCountryMapper _mapper;

    public LanguageDetectionServiceStub(LanguageCountryMapper mapper) => _mapper = mapper;

    public Task<LanguageDetectionResult> DetectAsync(string text, CancellationToken cancellationToken = default)
    {
        var language = SupportedLanguages.English;
        var country = _mapper.GetCountryForLanguage(language) ?? string.Empty;
        return Task.FromResult(new LanguageDetectionResult(language, country, true));
    }
}
