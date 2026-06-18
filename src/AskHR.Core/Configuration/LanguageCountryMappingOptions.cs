namespace AskHR.Core.Configuration;

public sealed class LanguageCountryMappingOptions
{
    public const string SectionName = "LanguageCountryMapping";

    public Dictionary<string, string> Mappings { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sr"] = "Serbia",
        ["sq"] = "Albania"
    };

    /// <summary>
    /// Office folders searched when the question is in English (cross-lingual retrieval).
    /// </summary>
    public List<string> EnglishSearchCountries { get; set; } = ["Serbia", "Albania"];
}
