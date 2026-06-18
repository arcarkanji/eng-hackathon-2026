namespace AskHR.Core.Models;

public sealed record AskResponse(
    string Answer,
    string DetectedLanguage,
    string Country,
    IReadOnlyList<Citation> Citations);