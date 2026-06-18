namespace AskHR.Infrastructure.Ingestion;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Infrastructure.SharePoint;
using Microsoft.Extensions.Options;

public sealed class DocumentIngestionService : IDocumentIngestionService
{
    private readonly SharePointDocumentService _sharePointDocuments;
    private readonly SharePointGraphClientFactory _graphFactory;
    private readonly SharePointOptions _sharePointOptions;
    private readonly PdfIndexingPipeline _indexingPipeline;

    public DocumentIngestionService(
        SharePointDocumentService sharePointDocuments,
        SharePointGraphClientFactory graphFactory,
        IOptions<SharePointOptions> sharePointOptions,
        PdfIndexingPipeline indexingPipeline)
    {
        _sharePointDocuments = sharePointDocuments;
        _graphFactory = graphFactory;
        _sharePointOptions = sharePointOptions.Value;
        _indexingPipeline = indexingPipeline;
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
        _indexingPipeline.DeleteSourceAsync(sharePointItemId, cancellationToken);

    public async Task IndexDriveItemAsync(
        Microsoft.Graph.Models.DriveItem item,
        string country,
        CancellationToken cancellationToken)
    {
        if (item.Id is null || item.Name?.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) != true)
        {
            return;
        }

        await using var stream = await _sharePointDocuments.DownloadAsync(item.Id, cancellationToken);
        var lastModified = item.LastModifiedDateTime ?? DateTimeOffset.UtcNow;
        await _indexingPipeline.IndexPdfStreamAsync(
            item.Id,
            item.Name ?? "document.pdf",
            item.WebUrl,
            country,
            stream,
            lastModified,
            cancellationToken);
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
