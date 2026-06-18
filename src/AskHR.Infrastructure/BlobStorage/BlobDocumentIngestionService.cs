namespace AskHR.Infrastructure.BlobStorage;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Infrastructure.Ingestion;
using Microsoft.Extensions.Options;

public sealed class BlobDocumentIngestionService : IDocumentIngestionService
{
    private readonly BlobDocumentService _blobDocuments;
    private readonly AzureBlobOptions _options;
    private readonly PdfIndexingPipeline _indexingPipeline;

    public BlobDocumentIngestionService(
        BlobDocumentService blobDocuments,
        IOptions<AzureBlobOptions> options,
        PdfIndexingPipeline indexingPipeline)
    {
        _blobDocuments = blobDocuments;
        _options = options.Value;
        _indexingPipeline = indexingPipeline;
    }

    public async Task ReindexAllAsync(CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        foreach (var country in _options.CountryPrefixes)
        {
            await ReindexCountryAsync(country, cancellationToken);
        }
    }

    public async Task ReindexCountryAsync(string country, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        var blobs = await _blobDocuments.ListPdfBlobsAsync(country, cancellationToken);
        foreach (var blob in blobs)
        {
            await IndexBlobAsync(blob, cancellationToken);
        }
    }

    public async Task ReindexItemAsync(string sharePointItemId, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        var blob = await _blobDocuments.GetBlobAsync(sharePointItemId, cancellationToken)
            ?? throw new InvalidOperationException($"Blob {sharePointItemId} was not found.");

        await IndexBlobAsync(blob, cancellationToken);
    }

    public Task DeleteItemAsync(string sharePointItemId, CancellationToken cancellationToken = default) =>
        _indexingPipeline.DeleteSourceAsync(sharePointItemId, cancellationToken);

    public async Task IndexBlobAsync(BlobDocumentInfo blob, CancellationToken cancellationToken)
    {
        await using var stream = await _blobDocuments.DownloadAsync(blob.BlobPath, cancellationToken);
        await _indexingPipeline.IndexPdfStreamAsync(
            blob.BlobPath,
            blob.FileName,
            blob.Url,
            blob.Country,
            stream,
            blob.LastModified,
            cancellationToken);
    }

    private void EnsureConfigured()
    {
        if (!_blobDocuments.IsConfigured())
        {
            throw new InvalidOperationException("Azure Blob Storage is not configured.");
        }
    }
}
