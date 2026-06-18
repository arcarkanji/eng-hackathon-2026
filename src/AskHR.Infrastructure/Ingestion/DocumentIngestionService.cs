namespace AskHR.Infrastructure.Ingestion;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using AskHR.Infrastructure.SharePoint;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class DocumentIngestionService : IDocumentIngestionService
{
    private readonly SharePointDocumentService _sharePointDocuments;
    private readonly SharePointGraphClientFactory _graphFactory;
    private readonly SharePointOptions _sharePointOptions;
    private readonly IngestionOptions _ingestionOptions;
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentIndexWriter _indexWriter;
    private readonly ILogger<DocumentIngestionService> _logger;

    public DocumentIngestionService(
        SharePointDocumentService sharePointDocuments,
        SharePointGraphClientFactory graphFactory,
        IOptions<SharePointOptions> sharePointOptions,
        IOptions<IngestionOptions> ingestionOptions,
        IEmbeddingService embeddingService,
        IDocumentIndexWriter indexWriter,
        ILogger<DocumentIngestionService> logger)
    {
        _sharePointDocuments = sharePointDocuments;
        _graphFactory = graphFactory;
        _sharePointOptions = sharePointOptions.Value;
        _ingestionOptions = ingestionOptions.Value;
        _embeddingService = embeddingService;
        _indexWriter = indexWriter;
        _logger = logger;
    }

    public async Task ReindexAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var country in _sharePointOptions.CountryFolders)
        {
            await ReindexCountryAsync(country, cancellationToken);
        }
    }

    public async Task ReindexCountryAsync(string country, CancellationToken cancellationToken = default)
    {
        EnsureSharePointConfigured();
        var items = await _sharePointDocuments.ListPdfItemsAsync(country, cancellationToken);
        foreach (var item in items)
        {
            if (!string.IsNullOrWhiteSpace(item.Id))
            {
                await IndexDriveItemAsync(item, country, cancellationToken);
            }
        }
    }

    public async Task ReindexItemAsync(string sharePointItemId, CancellationToken cancellationToken = default)
    {
        EnsureSharePointConfigured();
        var item = await _sharePointDocuments.GetItemAsync(sharePointItemId, cancellationToken)
            ?? throw new InvalidOperationException($"SharePoint item {sharePointItemId} was not found.");

        var country = ResolveCountry(item) ?? "Unknown";
        await IndexDriveItemAsync(item, country, cancellationToken);
    }

    public Task DeleteItemAsync(string sharePointItemId, CancellationToken cancellationToken = default) =>
        _indexWriter.DeleteBySharePointItemIdAsync(sharePointItemId, cancellationToken);

    public async Task IndexDriveItemAsync(
        Microsoft.Graph.Models.DriveItem item,
        string country,
        CancellationToken cancellationToken)
    {
        if (item.Id is null || item.Name?.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) != true)
        {
            return;
        }

        await _indexWriter.DeleteBySharePointItemIdAsync(item.Id, cancellationToken);
        await using var stream = await _sharePointDocuments.DownloadAsync(item.Id, cancellationToken);
        await IndexPdfStreamAsync(
            item.Id,
            item.Name ?? "document.pdf",
            item.WebUrl,
            country,
            stream,
            cancellationToken);
    }

    private async Task IndexPdfStreamAsync(
        string sharePointItemId,
        string fileName,
        string? sharePointUrl,
        string country,
        Stream pdfStream,
        CancellationToken cancellationToken)
    {
        var text = PdfTextExtractor.ExtractText(pdfStream);
        var chunks = TextChunker.Chunk(text, _ingestionOptions.ChunkSizeTokens, _ingestionOptions.ChunkOverlapTokens);
        var documents = new List<SearchDocumentRecord>();

        for (var index = 0; index < chunks.Count; index++)
        {
            var vector = await _embeddingService.CreateEmbeddingAsync(chunks[index], cancellationToken);
            documents.Add(new SearchDocumentRecord
            {
                Id = $"{sharePointItemId}_{index}",
                SharePointItemId = sharePointItemId,
                FileName = fileName,
                SharePointUrl = sharePointUrl,
                Country = country,
                Content = chunks[index],
                ContentVector = vector,
                ChunkIndex = index,
                LastModified = DateTimeOffset.UtcNow
            });
        }

        await _indexWriter.UpsertDocumentsAsync(documents, cancellationToken);
        _logger.LogInformation("Indexed {ChunkCount} chunks for {FileName} ({Country}).", documents.Count, fileName, country);
    }

    private string? ResolveCountry(Microsoft.Graph.Models.DriveItem item)
    {
        var path = item.ParentReference?.Path ?? item.WebUrl ?? string.Empty;
        return _sharePointOptions.CountryFolders.FirstOrDefault(country =>
            path.Contains($"/{country}", StringComparison.OrdinalIgnoreCase));
    }

    private void EnsureSharePointConfigured()
    {
        if (!_graphFactory.IsConfigured())
        {
            throw new InvalidOperationException("SharePoint is not configured.");
        }
    }
}
