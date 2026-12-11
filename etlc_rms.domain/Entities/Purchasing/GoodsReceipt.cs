using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Purchasing;

public class GoodsReceipt : BaseEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public Guid PurchaseOrderId { get; set; }
    public DateTime ReceivedDateUtc { get; set; } = DateTime.UtcNow;
    public Guid ReceivedByUserId { get; set; }
    public string? DeliveryNoteNumber { get; set; }
    public string? Notes { get; set; }
    public bool OverReceiveApproved { get; set; }
    public Guid? OverReceiveApprovedByUserId { get; set; }

    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public ICollection<GoodsReceiptLine> Lines { get; set; } = new List<GoodsReceiptLine>();
}
