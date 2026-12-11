namespace etlc_rms.domain.Common;

public abstract class BaseEntity : ISyncable
{
    public Guid Id { get; set; } = SequentialGuid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
}
