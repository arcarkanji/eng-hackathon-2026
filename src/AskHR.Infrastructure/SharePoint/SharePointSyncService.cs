namespace AskHR.Infrastructure.SharePoint;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class SharePointSyncService : ISharePointSyncService
{
    private readonly SharePointDocumentService _documents;
    private readonly SharePointGraphClientFactory _graphFactory;
    private readonly SharePointDeltaTokenStore _deltaStore;
    private readonly IDocumentIngestionService _ingestionService;
    private readonly SharePointOptions _options;
    private readonly ILogger<SharePointSyncService> _logger;

    public SharePointSyncService(
        SharePointDocumentService documents,
        SharePointGraphClientFactory graphFactory,
        SharePointDeltaTokenStore deltaStore,
        IDocumentIngestionService ingestionService,
        IOptions<SharePointOptions> options,
        ILogger<SharePointSyncService> logger)
    {
        _documents = documents;
        _graphFactory = graphFactory;
        _deltaStore = deltaStore;
        _ingestionService = ingestionService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SyncChangesAsync(CancellationToken cancellationToken = default)
    {
        if (!_graphFactory.IsConfigured())
        {
            _logger.LogDebug("SharePoint sync skipped because SharePoint is not configured.");
            return;
        }

        foreach (var country in _options.CountryFolders)
        {
            var deltaToken = _deltaStore.GetToken(country);
            var response = await _documents.GetDeltaAsync(country, deltaToken, cancellationToken);
            if (response?.Value is null)
            {
                continue;
            }

            foreach (var item in response.Value)
            {
                if (item.Deleted is not null && !string.IsNullOrWhiteSpace(item.Id))
                {
                    await _ingestionService.DeleteItemAsync(item.Id, cancellationToken);
                    continue;
                }

                if (item.File is not null && !string.IsNullOrWhiteSpace(item.Id))
                {
                    await _ingestionService.ReindexItemAsync(item.Id, cancellationToken);
                }
            }

            if (!string.IsNullOrWhiteSpace(response.OdataDeltaLink))
            {
                _deltaStore.SetToken(country, response.OdataDeltaLink);
            }
        }
    }
}
