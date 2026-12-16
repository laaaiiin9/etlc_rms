using System.Net.Http.Json;
using etlc_rms.contracts.Sync;
using etlc_rms.domain.Entities.Sync;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Sync;

public interface ISyncService
{
    Task<SyncStatusDto> GetStatusAsync(CancellationToken cancellationToken);
    Task<SyncStatusDto> TriggerSyncAsync(CancellationToken cancellationToken);
    Task<SyncBatchResultDto> ReceiveBatchAsync(SyncBatchRequest request, CancellationToken cancellationToken);
}

public sealed class SyncService : ISyncService
{
    private readonly RmsDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public SyncService(RmsDbContext db, IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<SyncStatusDto> GetStatusAsync(CancellationToken cancellationToken)
    {
        var mode = _configuration["App:Mode"] ?? "Store";
        var cloudBaseUrl = _configuration["Sync:CloudBaseUrl"] ?? string.Empty;
        var cloudConfigured = !string.IsNullOrWhiteSpace(cloudBaseUrl);

        var pendingCount = await _db.SyncOutboxes.CountAsync(x => x.SentAtUtc == null, cancellationToken);
        var failedCount = await _db.SyncOutboxes.CountAsync(x => x.SentAtUtc == null && x.Attempts > 0, cancellationToken);
        var state = await _db.SyncStates.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);

        string statusLabel;
        if (!cloudConfigured)
            statusLabel = "Local Only";
        else if (state != null && state.ConsecutiveFailures > 0)
            statusLabel = "Offline";
        else if (pendingCount > 0)
            statusLabel = "Pending";
        else
            statusLabel = "Synced";

        return new SyncStatusDto
        {
            Mode = mode,
            CloudConfigured = cloudConfigured,
            PendingOutboxCount = pendingCount,
            FailedOutboxCount = failedCount,
            LastSyncedAtUtc = state?.LastSuccessAtUtc,
            LastError = state?.LastError ?? string.Empty,
            StatusLabel = statusLabel
        };
    }

    public async Task<SyncStatusDto> TriggerSyncAsync(CancellationToken cancellationToken)
    {
        var cloudBaseUrl = (_configuration["Sync:CloudBaseUrl"] ?? string.Empty).TrimEnd('/');
        if (string.IsNullOrWhiteSpace(cloudBaseUrl))
        {
            return await GetStatusAsync(cancellationToken);
        }

        var batchSize = _configuration.GetValue("Sync:BatchSize", 100);
        var now = DateTime.UtcNow;

        var pending = await _db.SyncOutboxes
            .Where(x => x.SentAtUtc == null && (x.NextRetryAtUtc == null || x.NextRetryAtUtc <= now))
            .OrderBy(x => x.Sequence)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        var state = await _db.SyncStates.OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);
        if (state is null)
        {
            state = new SyncState { DeviceName = Environment.MachineName };
            _db.SyncStates.Add(state);
        }

        state.LastAttemptAtUtc = now;

        if (pending.Count == 0)
        {
            state.LastSuccessAtUtc = now;
            state.LastError = null;
            state.ConsecutiveFailures = 0;
            await _db.SaveChangesAsync(cancellationToken);
            return await GetStatusAsync(cancellationToken);
        }

        try
        {
            var client = _httpClientFactory.CreateClient("CloudSync");
            var deviceKey = _configuration["Sync:DeviceKey"] ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(deviceKey))
            {
                client.DefaultRequestHeaders.Remove("X-Device-Key");
                client.DefaultRequestHeaders.Add("X-Device-Key", deviceKey);
            }

            var payload = new SyncBatchRequest
            {
                DeviceId = state.DeviceName,
                Items = pending.Select(p => new SyncOutboxItemDto
                {
                    Id = p.Sequence,
                    EntityName = p.EntityName,
                    EntityId = p.EntityId.ToString(),
                    Operation = p.Operation.ToString(),
                    PayloadJson = p.PayloadJson,
                    CreatedAtUtc = p.CreatedAtUtc
                }).ToList()
            };

            var response = await client.PostAsJsonAsync($"{cloudBaseUrl}/api/sync/receive", payload, cancellationToken);
            response.EnsureSuccessStatusCode();

            foreach (var item in pending)
            {
                item.SentAtUtc = now;
                item.LastError = null;
            }

            state.LastSentSequence = pending.Max(x => x.Sequence);
            state.LastSuccessAtUtc = now;
            state.LastError = null;
            state.ConsecutiveFailures = 0;
        }
        catch (Exception ex)
        {
            state.ConsecutiveFailures++;
            state.LastError = ex.Message;
            foreach (var item in pending)
            {
                item.Attempts++;
                item.LastError = ex.Message;
                item.NextRetryAtUtc = now.AddSeconds(Math.Min(300, 30 * item.Attempts));
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return await GetStatusAsync(cancellationToken);
    }

    public async Task<SyncBatchResultDto> ReceiveBatchAsync(SyncBatchRequest request, CancellationToken cancellationToken)
    {
        var received = request.Items?.Count ?? 0;
        var processed = 0;
        var now = DateTime.UtcNow;

        if (request.Items != null)
        {
            foreach (var item in request.Items)
            {
                var entityId = int.TryParse(item.EntityId, out var parsed) ? parsed : 0;
                _db.SyncInboxes.Add(new SyncInbox
                {
                    MessageId = Guid.NewGuid(),
                    EntityName = item.EntityName ?? string.Empty,
                    EntityId = entityId,
                    ReceivedAtUtc = now
                });
                processed++;
            }

            await _db.SaveChangesAsync(cancellationToken);
        }

        return new SyncBatchResultDto
        {
            ReceivedCount = received,
            ProcessedCount = processed,
            ServerUtc = now
        };
    }
}
