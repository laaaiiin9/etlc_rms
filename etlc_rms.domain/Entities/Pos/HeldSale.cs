using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Pos;

public class HeldSale : BaseEntity
{
    public string ReferenceCode { get; set; } = string.Empty;
    public Guid CashierShiftId { get; set; }
    public Guid CashierUserId { get; set; }
    public Guid? CustomerId { get; set; }
    public string CartJson { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime HeldAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsResumed { get; set; }
}
