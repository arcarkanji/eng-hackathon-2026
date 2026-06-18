namespace AskHR.Infrastructure.Search;

using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Microsoft.Extensions.Logging;

public sealed class DevelopmentSearchSeedService
{
    private readonly IDocumentIndexWriter _indexWriter;
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentSearchService _searchService;
    private readonly ILogger<DevelopmentSearchSeedService> _logger;

    public DevelopmentSearchSeedService(
        IDocumentIndexWriter indexWriter,
        IEmbeddingService embeddingService,
        IDocumentSearchService searchService,
        ILogger<DevelopmentSearchSeedService> logger)
    {
        _indexWriter = indexWriter;
        _embeddingService = embeddingService;
        _searchService = searchService;
        _logger = logger;
    }

    public async Task SeedIfEmptyAsync(CancellationToken cancellationToken = default)
    {
        var existing = await _searchService.SearchAsync("annual leave", "UK", 1, cancellationToken);
        if (existing.Count > 0)
        {
            return;
        }

        var samples = new (string Country, string FileName, string Content)[]
        {
            ("UK", "uk-leave-policy.pdf", "UK employees receive 25 days of annual leave per year, plus public holidays."),
            ("Italy", "italy-leave-policy.pdf", "I dipendenti in Italia hanno diritto a 22 giorni di ferie annuali, oltre ai festivi."),
            ("Serbia", "serbia-leave-policy.pdf", "Zaposleni u Srbiji imaju pravo na 20 dana godišnjeg odmora godišnje.")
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
        _logger.LogInformation("Seeded {Count} development HR document chunks.", documents.Count);
    }
}
