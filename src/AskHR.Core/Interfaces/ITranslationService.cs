namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface ITranslationService
{
    Task<TranslateAnswerResponse> TranslateAsync(
        TranslateAnswerRequest request,
        CancellationToken cancellationToken = default);
}