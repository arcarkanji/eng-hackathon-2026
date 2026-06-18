namespace AskHR.Core.Interfaces;

public interface ISharePointSyncService
{
    Task SyncChangesAsync(CancellationToken cancellationToken = default);
}