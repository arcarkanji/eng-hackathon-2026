namespace AskHR.Core.Configuration;

public sealed class LanguageCountryMappingOptions
{
    public const string SectionName = "LanguageCountryMapping";
    public Dictionary<string, string> Mappings { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "UK",
        ["it"] = "Italy",
        ["sr"] = "Serbia"
    };
}