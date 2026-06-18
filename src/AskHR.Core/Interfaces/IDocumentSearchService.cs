namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface IDocumentSearchService
{
    Task<IReadOnlyList<DocumentChunk>> SearchAsync(
        string query,
        IReadOnlyList<string> countries,
        int topK,
        CancellationToken cancellationToken = default);
}
