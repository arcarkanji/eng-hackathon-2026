namespace AskHR.Core.Interfaces;

public interface IDocumentIngestionService
{
    Task ReindexAllAsync(CancellationToken cancellationToken = default);
    Task ReindexCountryAsync(string country, CancellationToken cancellationToken = default);
    Task ReindexItemAsync(string sharePointItemId, CancellationToken cancellationToken = default);
    Task DeleteItemAsync(string sharePointItemId, CancellationToken cancellationToken = default);
}