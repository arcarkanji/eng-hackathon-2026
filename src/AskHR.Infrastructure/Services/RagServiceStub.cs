namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class RagServiceStub : IRagService
{
    public Task<AskResponse> AskAsync(string question, CancellationToken cancellationToken = default) =>
        throw new NotImplementedException("RAG orchestration will be implemented in the next slice.");
}