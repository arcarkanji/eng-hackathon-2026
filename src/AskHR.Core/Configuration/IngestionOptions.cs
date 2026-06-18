namespace AskHR.Core.Configuration;

public sealed class IngestionOptions
{
    public const string SectionName = "Ingestion";
    public int PollingIntervalMinutes { get; set; } = 15;
    public int ChunkSizeTokens { get; set; } = 600;
    public int ChunkOverlapTokens { get; set; } = 100;
    public int MaxChunksPerQuery { get; set; } = 5;
}