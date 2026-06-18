namespace AskHR.Infrastructure.BlobStorage;

using System.Collections.Concurrent;

public sealed class BlobSyncStateStore
{
    private readonly ConcurrentDictionary<string, string> _etags = new(StringComparer.OrdinalIgnoreCase);

    public string? GetETag(string blobPath) =>
        _etags.TryGetValue(blobPath, out var etag) ? etag : null;

    public void SetETag(string blobPath, string? etag)
    {
        if (string.IsNullOrWhiteSpace(etag))
        {
            _etags.TryRemove(blobPath, out _);
            return;
        }

        _etags[blobPath] = etag;
    }

    public IReadOnlyCollection<string> GetTrackedPaths() => _etags.Keys.ToList();

    public void Remove(string blobPath) => _etags.TryRemove(blobPath, out _);
}
