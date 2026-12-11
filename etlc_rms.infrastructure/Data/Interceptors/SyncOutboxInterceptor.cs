using System.Text.Json;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Sync;
using etlc_rms.domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace etlc_rms.infrastructure.Data.Interceptors;

public sealed class SyncOutboxInterceptor : SaveChangesInterceptor
{
    private readonly SyncContext _syncContext;

    public SyncOutboxInterceptor(SyncContext syncContext)
    {
        _syncContext = syncContext;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ProcessSyncableChanges(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ProcessSyncableChanges(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ProcessSyncableChanges(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var outboxEntries = new List<SyncOutbox>();

        var entries = context.ChangeTracker.Entries<ISyncable>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        foreach (var entry in entries)
        {
            SyncOperation operation;

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.UpdatedAtUtc = now;
                operation = SyncOperation.Delete;
            }
            else if (entry.State == EntityState.Added)
            {
                if (entry.Entity.Id == Guid.Empty)
                {
                    entry.Entity.Id = SequentialGuid.NewGuid();
                }

                if (entry.Entity.CreatedAtUtc == default)
                {
                    entry.Entity.CreatedAtUtc = now;
                }

                entry.Entity.UpdatedAtUtc = now;
                if (!entry.Entity.CreatedBy.HasValue && _syncContext.CurrentUserId.HasValue)
                {
                    entry.Entity.CreatedBy = _syncContext.CurrentUserId;
                }

                operation = SyncOperation.Insert;
            }
            else
            {
                entry.Entity.UpdatedAtUtc = now;
                operation = entry.Entity.IsDeleted ? SyncOperation.Delete : SyncOperation.Update;
            }

            if (_syncContext.SuppressOutbox)
            {
                continue;
            }

            var payload = SerializeScalarProperties(entry);
            outboxEntries.Add(new SyncOutbox
            {
                MessageId = SequentialGuid.NewGuid(),
                EntityName = entry.Metadata.ClrType.Name,
                EntityId = entry.Entity.Id,
                Operation = operation,
                PayloadJson = payload,
                CreatedAtUtc = now,
                Attempts = 0
            });
        }

        if (outboxEntries.Count > 0)
        {
            context.Set<SyncOutbox>().AddRange(outboxEntries);
        }
    }

    private static string SerializeScalarProperties(EntityEntry<ISyncable> entry)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var property in entry.Properties)
        {
            if (property.Metadata.IsShadowProperty())
            {
                continue;
            }

            if (string.Equals(property.Metadata.Name, "RowVersion", StringComparison.Ordinal))
            {
                continue;
            }

            values[property.Metadata.Name] = property.CurrentValue;
        }

        return JsonSerializer.Serialize(values);
    }
}
