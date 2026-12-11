namespace etlc_rms.infrastructure.Data.Interceptors;

public sealed class SyncContext
{
    public bool SuppressOutbox { get; set; }
    public Guid? CurrentUserId { get; set; }
}
