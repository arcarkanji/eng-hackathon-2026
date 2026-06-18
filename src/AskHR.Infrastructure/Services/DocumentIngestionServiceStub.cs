namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;

public sealed class DocumentIngestionServiceStub : IDocumentIngestionService
{
    public Task ReindexAllAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task ReindexCountryAsync(string country, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task ReindexItemAsync(string sharePointItemId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task DeleteItemAsync(string sharePointItemId, CancellationToken cancellationToken = default) => Task.CompletedTask;
}