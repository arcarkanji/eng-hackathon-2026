namespace AskHR.Infrastructure.Search;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using Azure;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class SearchIndexService : ISearchIndexService
{
    private readonly SearchIndexClient _indexClient;
    private readonly AzureSearchOptions _options;
    private readonly ILogger<SearchIndexService> _logger;

    public SearchIndexService(
        SearchIndexClient indexClient,
        IOptions<AzureSearchOptions> options,
        ILogger<SearchIndexService> logger)
    {
        _indexClient = indexClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task EnsureIndexExistsAsync(CancellationToken cancellationToken = default)
    {
        var index = new SearchIndex(_options.IndexName)
        {
            Fields =
            {
                new SimpleField("id", SearchFieldDataType.String) { IsKey = true, IsFilterable = true },
                new SearchableField("sharePointItemId") { IsFilterable = true },
                new SearchableField("fileName") { IsFilterable = true },
                new SearchableField("sharePointUrl") { IsFilterable = false },
                new SearchableField("country") { IsFilterable = true, IsFacetable = true },
                new SearchableField("content") { IsFilterable = false },
                new VectorSearchField("contentVector", SearchIndexConstants.VectorDimensions, SearchIndexConstants.VectorProfileName),
                new SimpleField("chunkIndex", SearchFieldDataType.Int32) { IsFilterable = true, IsSortable = true },
                new SimpleField("pageNumber", SearchFieldDataType.Int32) { IsFilterable = true },
                new SimpleField("lastModified", SearchFieldDataType.DateTimeOffset) { IsFilterable = true, IsSortable = true }
            },
            VectorSearch = new VectorSearch
            {
                Profiles =
                {
                    new VectorSearchProfile(SearchIndexConstants.VectorProfileName, SearchIndexConstants.VectorAlgorithmName)
                },
                Algorithms =
                {
                    new HnswAlgorithmConfiguration(SearchIndexConstants.VectorAlgorithmName)
                }
            }
        };

        await _indexClient.CreateOrUpdateIndexAsync(index, cancellationToken: cancellationToken);
        _logger.LogInformation("Azure AI Search index {IndexName} is ready.", _options.IndexName);
    }
}
