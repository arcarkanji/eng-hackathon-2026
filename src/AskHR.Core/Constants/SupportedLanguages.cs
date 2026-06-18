namespace AskHR.Core.Constants;

public static class SupportedLanguages
{
    public const string English = "en";
    public const string Italian = "it";
    public const string Serbian = "sr";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        English, Italian, Serbian
    };

    public static bool IsSupported(string? languageCode) =>
        !string.IsNullOrWhiteSpace(languageCode) && All.Contains(languageCode);
}