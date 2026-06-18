namespace AskHR.Infrastructure.Search;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;

public sealed class DocumentIndexWriter : IDocumentIndexWriter
{
    private readonly SearchClient _searchClient;

    public DocumentIndexWriter(SearchClient searchClient) => _searchClient = searchClient;

    public async Task UpsertDocumentsAsync(
        IReadOnlyList<SearchDocumentRecord> documents,
        CancellationToken cancellationToken = default)
    {
        if (documents.Count == 0)
        {
            return;
        }

        var batch = IndexDocumentsBatch.Upload(documents);
        await _searchClient.IndexDocumentsAsync(batch, cancellationToken: cancellationToken);
    }

    public async Task DeleteBySharePointItemIdAsync(string sharePointItemId, CancellationToken cancellationToken = default)
    {
        var options = new SearchOptions
        {
            Filter = $"sharePointItemId eq '{sharePointItemId.Replace("'", "''", StringComparison.Ordinal)}'",
            Select = { "id" },
            Size = 1000
        };

        var response = await _searchClient.SearchAsync<SearchDocumentRecord>("*", options, cancellationToken);
        var ids = new List<string>();

        await foreach (var result in response.Value.GetResultsAsync())
        {
            if (!string.IsNullOrWhiteSpace(result.Document?.Id))
            {
                ids.Add(result.Document.Id);
            }
        }

        if (ids.Count == 0)
        {
            return;
        }

        var actions = ids.Select(id => IndexDocumentsAction.Delete(new SearchDocumentRecord { Id = id })).ToArray();
        await _searchClient.IndexDocumentsAsync(IndexDocumentsBatch.Create(actions), cancellationToken: cancellationToken);
    }
}
