using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Sync;

public class SyncState
{
    public Guid Id { get; set; } = SequentialGuid.NewGuid();
    public string DeviceName { get; set; } = Environment.MachineName;
    public long LastSentSequence { get; set; }
    public DateTime? LastAttemptAtUtc { get; set; }
    public DateTime? LastSuccessAtUtc { get; set; }
    public string? LastError { get; set; }
    public int ConsecutiveFailures { get; set; }
}
