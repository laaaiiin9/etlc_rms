namespace etlc_rms.domain.Common;

public abstract class BaseEntity : ISyncable
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
}
