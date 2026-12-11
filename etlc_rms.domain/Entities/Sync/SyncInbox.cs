namespace etlc_rms.domain.Entities.Sync;

public class SyncInbox
{
    public Guid MessageId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
}
