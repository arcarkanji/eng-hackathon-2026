namespace AskHR.Infrastructure.Ingestion;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class PdfIndexingPipeline
{
    private readonly IngestionOptions _ingestionOptions;
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentIndexWriter _indexWriter;
    private readonly ILogger<PdfIndexingPipeline> _logger;

    public PdfIndexingPipeline(
        IOptions<IngestionOptions> ingestionOptions,
        IEmbeddingService embeddingService,
        IDocumentIndexWriter indexWriter,
        ILogger<PdfIndexingPipeline> logger)
    {
        _ingestionOptions = ingestionOptions.Value;
        _embeddingService = embeddingService;
        _indexWriter = indexWriter;
        _logger = logger;
    }

    public async Task IndexPdfStreamAsync(
        string sourceItemId,
        string fileName,
        string? sourceUrl,
        string country,
        Stream pdfStream,
        DateTimeOffset lastModified,
        CancellationToken cancellationToken = default)
    {
        await _indexWriter.DeleteBySharePointItemIdAsync(sourceItemId, cancellationToken);

        var text = PdfTextExtractor.ExtractText(pdfStream);
        var chunks = TextChunker.Chunk(text, _ingestionOptions.ChunkSizeTokens, _ingestionOptions.ChunkOverlapTokens);
        var documents = new List<SearchDocumentRecord>();

        for (var index = 0; index < chunks.Count; index++)
        {
            var vector = await _embeddingService.CreateEmbeddingAsync(chunks[index], cancellationToken);
            documents.Add(new SearchDocumentRecord
            {
                Id = $"{SanitizeDocumentId(sourceItemId)}_{index}",
                SharePointItemId = sourceItemId,
                FileName = fileName,
                SharePointUrl = sourceUrl,
                Country = country,
                Content = chunks[index],
                ContentVector = vector,
                ChunkIndex = index,
                LastModified = lastModified
            });
        }

        await _indexWriter.UpsertDocumentsAsync(documents, cancellationToken);
        _logger.LogInformation("Indexed {ChunkCount} chunks for {FileName} ({Country}).", documents.Count, fileName, country);
    }

    public Task DeleteSourceAsync(string sourceItemId, CancellationToken cancellationToken = default) =>
        _indexWriter.DeleteBySharePointItemIdAsync(sourceItemId, cancellationToken);

    private static string SanitizeDocumentId(string sourceItemId)
    {
        // Replace any character that is not a letter, digit, underscore, dash, or equals sign
        var sanitized = System.Text.RegularExpressions.Regex.Replace(sourceItemId, @"[^a-zA-Z0-9_\-=]", "_");

        // Remove consecutive underscores
        while (sanitized.Contains("__"))
        {
            sanitized = sanitized.Replace("__", "_");
        }

        return sanitized.Trim('_');
    }
}
