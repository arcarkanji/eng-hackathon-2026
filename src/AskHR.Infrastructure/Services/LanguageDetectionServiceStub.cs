namespace AskHR.Infrastructure.Services;

using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using AskHR.Core.Services;
using Microsoft.Extensions.Options;
using AskHR.Core.Configuration;

public sealed class LanguageDetectionServiceStub : ILanguageDetectionService
{
    private readonly LanguageCountryMapper _mapper;

    public LanguageDetectionServiceStub(LanguageCountryMapper mapper) => _mapper = mapper;

    public Task<LanguageDetectionResult> DetectAsync(string text, CancellationToken cancellationToken = default)
    {
        // Placeholder: defaults to English until Azure-based detection is implemented.
        var language = SupportedLanguages.English;
        var country = _mapper.GetCountryForLanguage(language) ?? "UK";
        return Task.FromResult(new LanguageDetectionResult(language, country, true));
    }
}