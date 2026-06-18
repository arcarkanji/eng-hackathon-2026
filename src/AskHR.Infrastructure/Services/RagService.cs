namespace AskHR.Infrastructure.Services;

using AskHR.Core.Configuration;
using AskHR.Core.Constants;
using AskHR.Core.Interfaces;
using AskHR.Core.Models;
using AskHR.Core.Prompts;
using AskHR.Core.Services;
using Microsoft.Extensions.Options;

public sealed class RagService : IRagService
{
    private readonly ILanguageDetectionService _languageDetectionService;
    private readonly IDocumentSearchService _documentSearchService;
    private readonly IOpenAIChatService _chatService;
    private readonly LanguageCountryMapper _mapper;
    private readonly IngestionOptions _ingestionOptions;

    public RagService(
        ILanguageDetectionService languageDetectionService,
        IDocumentSearchService documentSearchService,
        IOpenAIChatService chatService,
        LanguageCountryMapper mapper,
        IOptions<IngestionOptions> ingestionOptions)
    {
        _languageDetectionService = languageDetectionService;
        _documentSearchService = documentSearchService;
        _chatService = chatService;
        _mapper = mapper;
        _ingestionOptions = ingestionOptions.Value;
    }

    public async Task<AskResponse> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        var detection = await _languageDetectionService.DetectAsync(question, cancellationToken);
        if (!detection.IsSupported)
        {
            return new AskResponse(
                AppConstants.UnsupportedLanguageMessage,
                detection.LanguageCode,
                detection.Country,
                []);
        }

        var searchCountries = _mapper.GetSearchCountriesForLanguage(detection.LanguageCode);
        var chunks = await _documentSearchService.SearchAsync(
            question,
            searchCountries,
            _ingestionOptions.MaxChunksPerQuery,
            cancellationToken);

        if (chunks.Count == 0)
        {
            var notAvailable = RagPrompts.NotAvailableMessages.TryGetValue(detection.LanguageCode, out var message)
                ? message
                : RagPrompts.NotAvailableMessages["en"];

            return new AskResponse(notAvailable, detection.LanguageCode, detection.Country, []);
        }

        var context = string.Join(
            "\n\n",
            chunks.Select((chunk, index) =>
                $"[Excerpt {index + 1} | Office: {chunk.Country} | Source: {chunk.FileName}]\n{chunk.Content}"));

        var systemPrompt = RagPrompts.BuildSystemPrompt(detection.LanguageCode);
        var userPrompt = $"""
            HR document excerpts:
            {context}

            Employee question:
            {SanitizeQuestion(question)}
            """;

        var answer = await _chatService.CompleteAsync(systemPrompt, userPrompt, cancellationToken);
        var citations = chunks
            .GroupBy(chunk => chunk.SharePointItemId)
            .Select(group => group.First())
            .Select(chunk => new Citation(chunk.FileName, chunk.SharePointUrl, chunk.Id, chunk.PageNumber))
            .ToList();

        return new AskResponse(answer.Trim(), detection.LanguageCode, detection.Country, citations);
    }

    private static string SanitizeQuestion(string question) =>
        new string(question.Where(ch => !char.IsControl(ch)).ToArray()).Trim();
}
