using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Inventory;

public class StockAdjustment : BaseEntity
{
    public string AdjustmentNumber { get; set; } = string.Empty;
    public DateTime AdjustmentDateUtc { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = string.Empty;
    public StockAdjustmentStatus Status { get; set; } = StockAdjustmentStatus.PendingApproval;
    public decimal TotalCostImpact { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? RejectionReason { get; set; }

    public ICollection<StockAdjustmentLine> Lines { get; set; } = new List<StockAdjustmentLine>();
}
