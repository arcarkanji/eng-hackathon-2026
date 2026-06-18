namespace AskHR.Core.Models;

public sealed record Citation(
    string FileName,
    string? SharePointUrl,
    string ChunkId,
    int? PageNumber);