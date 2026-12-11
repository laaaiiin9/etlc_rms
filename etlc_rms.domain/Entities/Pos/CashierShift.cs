using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Pos;

public class CashierShift : BaseEntity
{
    public string ShiftNumber { get; set; } = string.Empty;
    public Guid CashierUserId { get; set; }
    public DateTime OpenedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAtUtc { get; set; }
    public decimal OpeningCash { get; set; }
    public decimal ExpectedCash { get; set; }
    public decimal? CountedCash { get; set; }
    public decimal? CashVariance { get; set; }
    public CashierShiftStatus Status { get; set; } = CashierShiftStatus.Open;
    public string? Notes { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
