namespace AskHR.Infrastructure.Services;

using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using AskHR.Core.Services;

public sealed class LanguageDetectionServiceStub : ILanguageDetectionService
{
    private readonly LanguageCountryMapper _mapper;

    public LanguageDetectionServiceStub(LanguageCountryMapper mapper) => _mapper = mapper;

    public Task<LanguageDetectionResult> DetectAsync(string text, CancellationToken cancellationToken = default)
    {
        var language = SupportedLanguages.English;
        var country = _mapper.GetCountryForLanguage(language) ?? "UK";
        return Task.FromResult(new LanguageDetectionResult(language, country, true));
    }
}
