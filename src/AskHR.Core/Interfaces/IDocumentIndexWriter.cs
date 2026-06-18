namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface IDocumentIndexWriter
{
    Task UpsertDocumentsAsync(IReadOnlyList<SearchDocumentRecord> documents, CancellationToken cancellationToken = default);

    Task DeleteBySharePointItemIdAsync(string sharePointItemId, CancellationToken cancellationToken = default);
}
