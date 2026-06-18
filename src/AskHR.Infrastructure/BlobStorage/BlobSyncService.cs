namespace AskHR.Infrastructure.BlobStorage;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class BlobSyncService : IBlobSyncService
{
    private readonly BlobDocumentService _blobDocuments;
    private readonly BlobDocumentIngestionService _ingestionService;
    private readonly BlobSyncStateStore _stateStore;
    private readonly AzureBlobOptions _options;
    private readonly ILogger<BlobSyncService> _logger;

    public BlobSyncService(
        BlobDocumentService blobDocuments,
        BlobDocumentIngestionService ingestionService,
        BlobSyncStateStore stateStore,
        IOptions<AzureBlobOptions> options,
        ILogger<BlobSyncService> logger)
    {
        _blobDocuments = blobDocuments;
        _ingestionService = ingestionService;
        _stateStore = stateStore;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SyncChangesAsync(CancellationToken cancellationToken = default)
    {
        if (!_blobDocuments.IsConfigured())
        {
            _logger.LogDebug("Blob sync skipped because Azure Blob Storage is not configured.");
            return;
        }

        var currentPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var country in _options.CountryPrefixes)
        {
            var blobs = await _blobDocuments.ListPdfBlobsAsync(country, cancellationToken);
            foreach (var blob in blobs)
            {
                currentPaths.Add(blob.BlobPath);
                var knownEtag = _stateStore.GetETag(blob.BlobPath);
                if (string.Equals(knownEtag, blob.ETag, StringComparison.Ordinal))
                {
                    continue;
                }


                try
                {
                    await _ingestionService.IndexBlobAsync(blob, cancellationToken);
                }
                catch(Exception ex)
                {
                    _logger.LogInformation("asd");
                }

                _stateStore.SetETag(blob.BlobPath, blob.ETag);
                _logger.LogInformation("Synced blob {BlobPath}.", blob.BlobPath);
            }
        }

        foreach (var trackedPath in _stateStore.GetTrackedPaths())
        {
            if (currentPaths.Contains(trackedPath))
            {
                continue;
            }

            await _ingestionService.DeleteItemAsync(trackedPath, cancellationToken);
            _stateStore.Remove(trackedPath);
            _logger.LogInformation("Removed indexed blob {BlobPath}.", trackedPath);
        }
    }
}
