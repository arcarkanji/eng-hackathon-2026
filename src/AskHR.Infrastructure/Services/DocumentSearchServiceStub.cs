namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;

public sealed class DocumentSearchServiceStub : IDocumentSearchService
{
    public Task<IReadOnlyList<DocumentChunk>> SearchAsync(
        string query,
        IReadOnlyList<string> countries,
        int topK,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DocumentChunk>>(Array.Empty<DocumentChunk>());
}
