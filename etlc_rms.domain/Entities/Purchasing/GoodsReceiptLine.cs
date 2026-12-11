using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Inventory;

namespace etlc_rms.domain.Entities.Purchasing;

public class GoodsReceiptLine : BaseEntity
{
    public Guid GoodsReceiptId { get; set; }
    public Guid PurchaseOrderLineId { get; set; }
    public Guid ProductId { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal DamagedQuantity { get; set; }
    public decimal MissingQuantity { get; set; }
    public decimal PendingQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public string? Notes { get; set; }

    public GoodsReceipt GoodsReceipt { get; set; } = null!;
    public PurchaseOrderLine PurchaseOrderLine { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
