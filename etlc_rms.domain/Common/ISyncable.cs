namespace etlc_rms.domain.Common;

public interface ISyncable
{
    Guid Id { get; set; }
    DateTime CreatedAtUtc { get; set; }
    DateTime UpdatedAtUtc { get; set; }
    Guid? CreatedBy { get; set; }
    bool IsDeleted { get; set; }
}
