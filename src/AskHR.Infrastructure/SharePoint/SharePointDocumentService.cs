namespace AskHR.Infrastructure.SharePoint;

using AskHR.Core.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Drives.Item.Items.Item.Delta;
using Microsoft.Graph.Models;

public sealed class SharePointDocumentService
{
    private readonly SharePointGraphClientFactory _clientFactory;
    private readonly SharePointOptions _options;
    private readonly ILogger<SharePointDocumentService> _logger;

    public SharePointDocumentService(
        SharePointGraphClientFactory clientFactory,
        IOptions<SharePointOptions> options,
        ILogger<SharePointDocumentService> logger)
    {
        _clientFactory = clientFactory;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<DriveItem>> ListPdfItemsAsync(string country, CancellationToken cancellationToken)
    {
        var client = _clientFactory.CreateClient();
        var folderPath = $"{_options.RootFolderPath.TrimEnd('/')}/{country}";
        var children = await client.Drives[_options.DriveId]
            .Root
            .ItemWithPath(folderPath)
            .Children
            .GetAsync(cancellationToken: cancellationToken);

        return children?.Value?
            .Where(item => item.File is not null && item.Name?.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) == true)
            .ToList() ?? [];
    }

    public async Task<Stream> DownloadAsync(string itemId, CancellationToken cancellationToken)
    {
        var client = _clientFactory.CreateClient();
        return await client.Drives[_options.DriveId].Items[itemId].Content.GetAsync(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"Unable to download SharePoint item {itemId}.");
    }

    public async Task<DriveItem?> GetItemAsync(string itemId, CancellationToken cancellationToken)
    {
        var client = _clientFactory.CreateClient();
        return await client.Drives[_options.DriveId].Items[itemId].GetAsync(cancellationToken: cancellationToken);
    }

    public async Task<DeltaGetResponse?> GetDeltaAsync(
        string country,
        string? deltaToken,
        CancellationToken cancellationToken)
    {
        var client = _clientFactory.CreateClient();
        var folderPath = $"{_options.RootFolderPath.TrimEnd('/')}/{country}";

        if (string.IsNullOrWhiteSpace(deltaToken))
        {
            return await client.Drives[_options.DriveId]
                .Root
                .ItemWithPath(folderPath)
                .Delta
                .GetAsDeltaGetResponseAsync(cancellationToken: cancellationToken);
        }

        return await client.Drives[_options.DriveId]
            .Items["root"]
            .Delta
            .WithUrl(deltaToken)
            .GetAsDeltaGetResponseAsync(cancellationToken: cancellationToken);
    }
}
