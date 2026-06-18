namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;

public sealed class BlobSyncServiceStub : IBlobSyncService
{
    public Task SyncChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
