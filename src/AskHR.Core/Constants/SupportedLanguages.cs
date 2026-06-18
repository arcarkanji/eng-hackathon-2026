namespace AskHR.Core.Constants;

public static class SupportedLanguages
{
    public const string English = "en";
    public const string Serbian = "sr";
    public const string Albanian = "sq";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        English, Serbian, Albanian
    };

    public static bool IsSupported(string? languageCode) =>
        !string.IsNullOrWhiteSpace(languageCode) && All.Contains(languageCode);
}
