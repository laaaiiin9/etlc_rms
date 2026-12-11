using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Pos;

public class SaleReturn : BaseEntity
{
    public string ReturnNumber { get; set; } = string.Empty;
    public Guid SaleId { get; set; }
    public Guid CashierShiftId { get; set; }
    public DateTime ReturnDateUtc { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = string.Empty;
    public decimal RefundAmount { get; set; }
    public PaymentMethod RefundMethod { get; set; }
    public decimal LoyaltyPointsReversed { get; set; }
    public Guid ApprovedByUserId { get; set; }

    public Sale Sale { get; set; } = null!;
    public CashierShift CashierShift { get; set; } = null!;
    public ICollection<SaleReturnLine> Lines { get; set; } = new List<SaleReturnLine>();
}
