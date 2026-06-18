namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface IDocumentSearchService
{
    Task<IReadOnlyList<DocumentChunk>> SearchAsync(
        string query,
        string country,
        int topK,
        CancellationToken cancellationToken = default);
}