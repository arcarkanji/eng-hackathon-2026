namespace AskHR.Core.Interfaces;

public interface IBlobSyncService
{
    Task SyncChangesAsync(CancellationToken cancellationToken = default);
}
