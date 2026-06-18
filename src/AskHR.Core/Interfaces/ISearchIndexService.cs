namespace AskHR.Core.Interfaces;

public interface ISearchIndexService
{
    Task EnsureIndexExistsAsync(CancellationToken cancellationToken = default);
}
