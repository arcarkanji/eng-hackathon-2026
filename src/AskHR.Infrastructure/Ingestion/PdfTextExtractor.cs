namespace AskHR.Infrastructure.Ingestion;

using UglyToad.PdfPig;

public static class PdfTextExtractor
{
    public static string ExtractText(Stream pdfStream)
    {
        using var document = PdfDocument.Open(pdfStream);
        return string.Join(
            "\n",
            document.GetPages().Select(page => page.Text).Where(text => !string.IsNullOrWhiteSpace(text)));
    }
}
