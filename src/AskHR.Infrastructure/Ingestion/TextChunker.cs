namespace AskHR.Infrastructure.Ingestion;

public static class TextChunker
{
    public static IReadOnlyList<string> Chunk(string text, int chunkSizeTokens, int overlapTokens)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var chunkSize = Math.Max(chunkSizeTokens * 4, 200);
        var overlap = Math.Max(overlapTokens * 4, 0);
        var chunks = new List<string>();
        var start = 0;

        while (start < text.Length)
        {
            var length = Math.Min(chunkSize, text.Length - start);
            var chunk = text.Substring(start, length).Trim();
            if (chunk.Length > 0)
            {
                chunks.Add(chunk);
            }

            if (start + length >= text.Length)
            {
                break;
            }

            start += Math.Max(1, chunkSize - overlap);
        }

        return chunks;
    }
}
