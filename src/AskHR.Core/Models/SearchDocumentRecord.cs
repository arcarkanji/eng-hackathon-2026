namespace AskHR.Core.Models;

public sealed class SearchDocumentRecord
{
    public string Id { get; set; } = string.Empty;

    public string SharePointItemId { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string? SharePointUrl { get; set; }

    public string Country { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public IReadOnlyList<float> ContentVector { get; set; } = [];

    public int ChunkIndex { get; set; }

    public int? PageNumber { get; set; }

    public DateTimeOffset LastModified { get; set; }
}
