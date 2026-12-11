using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Sync;

public class SyncOutbox
{
    public long Sequence { get; set; }
    public Guid MessageId { get; set; } = SequentialGuid.NewGuid();
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public SyncOperation Operation { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SentAtUtc { get; set; }
    public int Attempts { get; set; }
    public DateTime? NextRetryAtUtc { get; set; }
    public string? LastError { get; set; }
}
