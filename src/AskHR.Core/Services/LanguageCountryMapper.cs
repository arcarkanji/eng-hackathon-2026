namespace AskHR.Core.Services;

using AskHR.Core.Configuration;
using Microsoft.Extensions.Options;

public sealed class LanguageCountryMapper
{
    private readonly LanguageCountryMappingOptions _options;

    public LanguageCountryMapper(IOptions<LanguageCountryMappingOptions> options)
    {
        _options = options.Value;
    }

    public string? GetCountryForLanguage(string languageCode)
    {
        return _options.Mappings.TryGetValue(languageCode, out var country) ? country : null;
    }
}