namespace AskHR.Core.Services;

using AskHR.Core.Configuration;
using AskHR.Core.Constants;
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
        if (string.Equals(languageCode, SupportedLanguages.English, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return _options.Mappings.TryGetValue(languageCode, out var country) ? country : null;
    }

    public IReadOnlyList<string> GetSearchCountriesForLanguage(string languageCode)
    {
        if (string.Equals(languageCode, SupportedLanguages.English, StringComparison.OrdinalIgnoreCase))
        {
            return _options.EnglishSearchCountries
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        var country = GetCountryForLanguage(languageCode);
        return country is null ? [] : [country];
    }
}
