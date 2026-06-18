namespace AskHR.Infrastructure.Search;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Microsoft.Extensions.Logging;

public sealed class DevelopmentSearchSeedService
{
    private readonly IDocumentIndexWriter _indexWriter;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<DevelopmentSearchSeedService> _logger;

    public DevelopmentSearchSeedService(
        IDocumentIndexWriter indexWriter,
        IEmbeddingService embeddingService,
        ILogger<DevelopmentSearchSeedService> logger)
    {
        _indexWriter = indexWriter;
        _embeddingService = embeddingService;
        _logger = logger;
    }

    public async Task SeedIfEmptyAsync(CancellationToken cancellationToken = default)
    {
        var samples = new (string Country, string FileName, string Content)[]
        {
            ("Serbia", "serbia-leave-policy.pdf", "Zaposleni u Srbiji imaju pravo na 20 dana godišnjeg odmora godišnje, plus državni praznici."),
            ("Albania", "albania-leave-policy.pdf", "Punonjësit në Shqipëri kanë të drejtë në 22 ditë pushim vjetor, plus festat zyrtare.")
        };

        var documents = new List<SearchDocumentRecord>();
        foreach (var sample in samples)
        {
            var vector = await _embeddingService.CreateEmbeddingAsync(sample.Content, cancellationToken);
            documents.Add(new SearchDocumentRecord
            {
                Id = $"{sample.Country.ToLowerInvariant()}-seed-0",
                SharePointItemId = $"seed-{sample.Country.ToLowerInvariant()}",
                FileName = sample.FileName,
                SharePointUrl = $"https://contoso.sharepoint.com/HR/{sample.Country}/{sample.FileName}",
                Country = sample.Country,
                Content = sample.Content,
                ContentVector = vector,
                ChunkIndex = 0,
                PageNumber = 1,
                LastModified = DateTimeOffset.UtcNow
            });
        }

        await _indexWriter.UpsertDocumentsAsync(documents, cancellationToken);
        _logger.LogInformation("Ensured {Count} development HR document chunks are indexed.", documents.Count);
    }
}
