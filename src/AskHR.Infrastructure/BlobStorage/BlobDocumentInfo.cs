namespace AskHR.Infrastructure.BlobStorage;

public sealed record BlobDocumentInfo(
    string BlobPath,
    string FileName,
    string Country,
    string? ETag,
    DateTimeOffset LastModified,
    string Url);
