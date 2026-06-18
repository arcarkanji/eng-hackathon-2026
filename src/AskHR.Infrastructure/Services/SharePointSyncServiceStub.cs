namespace AskHR.Infrastructure.Services;

using AskHR.Core.Interfaces;

public sealed class SharePointSyncServiceStub : ISharePointSyncService
{
    public Task SyncChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}