using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Purchasing;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Disbursement;

public class SupplierInvoice : BaseEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public Guid? GoodsReceiptId { get; set; }
    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime DueDateUtc { get; set; }
    public decimal InvoicedAmount { get; set; }
    public decimal AcceptedPayableAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public bool HasMatchDiscrepancy { get; set; }
    public string? DiscrepancyNotes { get; set; }
    public SupplierInvoiceStatus Status { get; set; } = SupplierInvoiceStatus.Unpaid;
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Supplier Supplier { get; set; } = null!;
    public PurchaseOrder? PurchaseOrder { get; set; }
    public GoodsReceipt? GoodsReceipt { get; set; }
    public ICollection<Disbursement> Disbursements { get; set; } = new List<Disbursement>();
}
