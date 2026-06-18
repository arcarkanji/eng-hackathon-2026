namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class TranslationServiceStub : ITranslationService
{
    public Task<TranslateAnswerResponse> TranslateAsync(
        TranslateAnswerRequest request,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException("Translation will be implemented in a later slice.");
}