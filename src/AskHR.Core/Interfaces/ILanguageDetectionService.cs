namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface ILanguageDetectionService
{
    Task<LanguageDetectionResult> DetectAsync(string text, CancellationToken cancellationToken = default);
}