namespace etlc_rms.domain.Common;

public interface ISyncable
{
    int Id { get; set; }
    DateTime CreatedAtUtc { get; set; }
    DateTime UpdatedAtUtc { get; set; }
    int? CreatedBy { get; set; }
    bool IsDeleted { get; set; }
}
