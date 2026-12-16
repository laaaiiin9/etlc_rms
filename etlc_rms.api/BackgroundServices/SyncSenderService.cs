using etlc_rms.api.Services.Sync;

namespace etlc_rms.api.BackgroundServices;

public sealed class SyncSenderService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SyncSenderService> _logger;

    public SyncSenderService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<SyncSenderService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var mode = _configuration["App:Mode"] ?? "Store";
        if (string.Equals(mode, "Cloud", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var intervalSeconds = Math.Max(15, _configuration.GetValue("Sync:IntervalSeconds", 60));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cloudBaseUrl = _configuration["Sync:CloudBaseUrl"];
                if (!string.IsNullOrWhiteSpace(cloudBaseUrl))
                {
                    using var scope = _scopeFactory.CreateScope();
                    var syncService = scope.ServiceProvider.GetRequiredService<ISyncService>();
                    await syncService.TriggerSyncAsync(stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Background cloud sync cycle failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }
}
