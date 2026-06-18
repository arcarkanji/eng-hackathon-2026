namespace AskHR.Core.Models;

public sealed record DocumentChunk(
    string Id,
    string SharePointItemId,
    string FileName,
    string? SharePointUrl,
    string Country,
    string Content,
    int ChunkIndex,
    int? PageNumber,
    DateTimeOffset LastModified);