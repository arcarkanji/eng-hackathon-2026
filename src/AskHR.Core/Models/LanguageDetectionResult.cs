namespace AskHR.Core.Models;

public sealed record LanguageDetectionResult(
    string LanguageCode,
    string Country,
    bool IsSupported);