namespace AskHR.Worker.Workers;

using AskHR.Core.Configuration;
using AskHR.Core.Interfaces;
using Microsoft.Extensions.Options;

public sealed class BlobSyncWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BlobSyncWorker> _logger;
    private readonly IngestionOptions _options;

    public BlobSyncWorker(
        IServiceProvider serviceProvider,
        ILogger<BlobSyncWorker> logger,
        IOptions<IngestionOptions> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Blob sync worker started. Polling every {Minutes} minutes.", _options.PollingIntervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var syncService = scope.ServiceProvider.GetRequiredService<IBlobSyncService>();
                await syncService.SyncChangesAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Blob sync failed.");
            }

            await Task.Delay(TimeSpan.FromMinutes(_options.PollingIntervalMinutes), stoppingToken);
        }
    }
}
