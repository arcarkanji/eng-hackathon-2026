namespace AskHR.Infrastructure.Search;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Logging;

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
        IReadOnlyList<string> countries,
        int topK,
        CancellationToken cancellationToken = default)
    {
        var embedding = await _embeddingService.CreateEmbeddingAsync(query, cancellationToken);

        var options = new SearchOptions
        {
            Size = topK,
            Select = { "id", "sharePointItemId", "fileName", "sharePointUrl", "country", "content", "chunkIndex", "pageNumber", "lastModified" }
        };

        if (countries.Count > 0)
        {
            options.Filter = BuildCountryFilter(countries);
        }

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
            if (result.Document is null || string.IsNullOrWhiteSpace(result.Document.Content))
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

        _logger.LogInformation(
            "Retrieved {Count} chunks for countries [{Countries}].",
            chunks.Count,
            string.Join(", ", countries));

        return chunks;
    }

    private static string BuildCountryFilter(IReadOnlyList<string> countries)
    {
        if (countries.Count == 1)
        {
            return $"country eq '{EscapeOData(countries[0])}'";
        }

        var clauses = countries.Select(country => $"country eq '{EscapeOData(country)}'");
        return $"({string.Join(" or ", clauses)})";
    }

    private static string EscapeOData(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
