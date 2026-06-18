namespace AskHR.Infrastructure.BlobStorage;

using AskHR.Core.Configuration;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.IO;

public sealed class BlobDocumentService
{
    private readonly BlobContainerClient _container;
    private readonly AzureBlobOptions _options;
    private readonly ILogger<BlobDocumentService> _logger;

    public BlobDocumentService(IOptions<AzureBlobOptions> options, ILogger<BlobDocumentService> logger)
    {
        _options = options.Value;
        _logger = logger;
        _container = new BlobContainerClient(_options.ConnectionString, _options.ContainerName);
    }

    public bool IsConfigured() =>
        !string.IsNullOrWhiteSpace(_options.ConnectionString) &&
        !string.IsNullOrWhiteSpace(_options.ContainerName);

    public async Task<IReadOnlyList<BlobDocumentInfo>> ListPdfBlobsAsync(
        string countryPrefix,
        CancellationToken cancellationToken = default)
    {
        var prefix = $"{countryPrefix.TrimEnd('/')}/";
        var results = new List<BlobDocumentInfo>();

        await foreach (var blob in _container.GetBlobsAsync(BlobTraits.Metadata, BlobStates.None, prefix, cancellationToken))
        {
            if (!blob.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var blobClient = _container.GetBlobClient(blob.Name);
            results.Add(new BlobDocumentInfo(
                blob.Name,
                Path.GetFileName(blob.Name),
                countryPrefix,
                blob.Properties.ETag?.ToString(),
                blob.Properties.LastModified ?? DateTimeOffset.UtcNow,
                blobClient.Uri.ToString()));
        }

        _logger.LogDebug("Listed {Count} PDF blobs under prefix {Prefix}.", results.Count, prefix);
        return results;
    }

    public async Task<Stream> DownloadAsync(string blobPath, CancellationToken cancellationToken = default)
    {
        var blobClient = _container.GetBlobClient(blobPath);
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);

        var memoryStream = new MemoryStream();
        await response.Value.Content.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;
        return memoryStream;
    }

    public async Task<BlobDocumentInfo?> GetBlobAsync(string blobPath, CancellationToken cancellationToken = default)
    {
        var blobClient = _container.GetBlobClient(blobPath);
        if (!await blobClient.ExistsAsync(cancellationToken))
        {
            return null;
        }

        var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
        var country = _options.CountryPrefixes.FirstOrDefault(prefix =>
            blobPath.StartsWith($"{prefix}/", StringComparison.OrdinalIgnoreCase)) ?? "Unknown";

        return new BlobDocumentInfo(
            blobPath,
            Path.GetFileName(blobPath),
            country,
            properties.Value.ETag.ToString(),
            properties.Value.LastModified,
            blobClient.Uri.ToString());
    }
}
