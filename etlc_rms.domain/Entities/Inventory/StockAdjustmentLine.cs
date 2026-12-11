using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Inventory;

public class StockAdjustmentLine : BaseEntity
{
    public Guid StockAdjustmentId { get; set; }
    public Guid ProductId { get; set; }
    public decimal SystemQuantity { get; set; }
    public decimal CountedQuantity { get; set; }
    public decimal QuantityDelta { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCostImpact { get; set; }
    public string? LineReason { get; set; }

    public StockAdjustment StockAdjustment { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
