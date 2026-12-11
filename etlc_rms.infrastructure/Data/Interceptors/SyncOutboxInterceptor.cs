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
    private readonly List<PendingOutboxItem> _pendingAdded = new();
    private bool _writingDeferredOutbox;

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

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        FlushDeferredAddedOutbox(eventData.Context);
        return base.SavedChanges(eventData, result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        await FlushDeferredAddedOutboxAsync(eventData.Context, cancellationToken);
        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        _pendingAdded.Clear();
        base.SaveChangesFailed(eventData);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _pendingAdded.Clear();
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    private void ProcessSyncableChanges(DbContext? context)
    {
        if (context is null || _writingDeferredOutbox)
        {
            return;
        }

        _pendingAdded.Clear();
        var now = DateTime.UtcNow;
        var immediateOutbox = new List<SyncOutbox>();

        var entries = context.ChangeTracker.Entries<ISyncable>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.UpdatedAtUtc = now;

                if (!_syncContext.SuppressOutbox)
                {
                    immediateOutbox.Add(BuildOutboxRow(entry, SyncOperation.Delete, now));
                }
            }
            else if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAtUtc == default)
                {
                    entry.Entity.CreatedAtUtc = now;
                }

                entry.Entity.UpdatedAtUtc = now;
                if (!entry.Entity.CreatedBy.HasValue && _syncContext.CurrentUserId.HasValue)
                {
                    entry.Entity.CreatedBy = _syncContext.CurrentUserId;
                }

                if (!_syncContext.SuppressOutbox)
                {
                    // Defer Added entities until SQL Server assigns the IDENTITY Id in SavedChanges
                    _pendingAdded.Add(new PendingOutboxItem(entry, now));
                }
            }
            else
            {
                entry.Entity.UpdatedAtUtc = now;
                if (!_syncContext.SuppressOutbox)
                {
                    var op = entry.Entity.IsDeleted ? SyncOperation.Delete : SyncOperation.Update;
                    immediateOutbox.Add(BuildOutboxRow(entry, op, now));
                }
            }
        }

        if (immediateOutbox.Count > 0)
        {
            context.Set<SyncOutbox>().AddRange(immediateOutbox);
        }
    }

    private void FlushDeferredAddedOutbox(DbContext? context)
    {
        if (context is null || _writingDeferredOutbox || _pendingAdded.Count == 0)
        {
            return;
        }

        var items = _pendingAdded.ToList();
        _pendingAdded.Clear();

        _writingDeferredOutbox = true;
        try
        {
            foreach (var item in items)
            {
                context.Set<SyncOutbox>().Add(BuildOutboxRow(item.Entry, SyncOperation.Insert, item.TimestampUtc));
            }
            context.SaveChanges();
        }
        finally
        {
            _writingDeferredOutbox = false;
        }
    }

    private async Task FlushDeferredAddedOutboxAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null || _writingDeferredOutbox || _pendingAdded.Count == 0)
        {
            return;
        }

        var items = _pendingAdded.ToList();
        _pendingAdded.Clear();

        _writingDeferredOutbox = true;
        try
        {
            foreach (var item in items)
            {
                context.Set<SyncOutbox>().Add(BuildOutboxRow(item.Entry, SyncOperation.Insert, item.TimestampUtc));
            }
            await context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _writingDeferredOutbox = false;
        }
    }

    private static SyncOutbox BuildOutboxRow(EntityEntry<ISyncable> entry, SyncOperation operation, DateTime timestampUtc)
    {
        return new SyncOutbox
        {
            MessageId = SequentialGuid.NewGuid(),
            EntityName = entry.Metadata.ClrType.Name,
            EntityId = entry.Entity.Id,
            Operation = operation,
            PayloadJson = SerializeScalarProperties(entry),
            CreatedAtUtc = timestampUtc,
            Attempts = 0
        };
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

    private sealed class PendingOutboxItem
    {
        public EntityEntry<ISyncable> Entry { get; }
        public DateTime TimestampUtc { get; }

        public PendingOutboxItem(EntityEntry<ISyncable> entry, DateTime timestampUtc)
        {
            Entry = entry;
            TimestampUtc = timestampUtc;
        }
    }
}
