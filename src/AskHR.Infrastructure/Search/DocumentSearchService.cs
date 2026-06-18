namespace AskHR.Infrastructure.Search;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class DocumentSearchService : IDocumentSearchService
{
    private readonly SearchClient _searchClient;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<DocumentSearchService> _logger;

    public DocumentSearchService(
        SearchClient searchClient,
        IEmbeddingService embeddingService,
        ILogger<DocumentSearchService> logger)
    {
        _searchClient = searchClient;
        _embeddingService = embeddingService;
        _logger = logger;
    }

    public async Task<IReadOnlyList<DocumentChunk>> SearchAsync(
        string query,
        string country,
        int topK,
        CancellationToken cancellationToken = default)
    {
        var embedding = await _embeddingService.CreateEmbeddingAsync(query, cancellationToken);

        var options = new SearchOptions
        {
            Size = topK,
            Filter = $"country eq '{EscapeOData(country)}'",
            Select = { "id", "sharePointItemId", "fileName", "sharePointUrl", "country", "content", "chunkIndex", "pageNumber", "lastModified" }
        };

        options.VectorSearch = new VectorSearchOptions
        {
            Queries =
            {
                new VectorizedQuery(embedding)
                {
                    KNearestNeighborsCount = topK,
                    Fields = { "contentVector" }
                }
            }
        };

        var response = await _searchClient.SearchAsync<SearchDocumentRecord>(query, options, cancellationToken);
        var chunks = new List<DocumentChunk>();

        await foreach (var result in response.Value.GetResultsAsync())
        {
            if (result.Document is null)
            {
                continue;
            }

            var doc = result.Document;
            chunks.Add(new DocumentChunk(
                doc.Id,
                doc.SharePointItemId,
                doc.FileName,
                doc.SharePointUrl,
                doc.Country,
                doc.Content,
                doc.ChunkIndex,
                doc.PageNumber,
                doc.LastModified));
        }

        _logger.LogInformation("Retrieved {Count} chunks for country {Country}.", chunks.Count, country);
        return chunks;
    }

    private static string EscapeOData(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
