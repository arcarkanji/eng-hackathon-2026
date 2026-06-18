namespace AskHR.Infrastructure.Search;

using AskHR.Core.Interfaces;

public sealed class NoOpSearchIndexService : ISearchIndexService
{
    public Task EnsureIndexExistsAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
