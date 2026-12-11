using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Disbursement;

public class Disbursement : BaseEntity
{
    public string DisbursementNumber { get; set; } = string.Empty;
    public Guid SupplierInvoiceId { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public DisbursementStatus Status { get; set; } = DisbursementStatus.Posted;
    public Guid? ReversedByUserId { get; set; }
    public DateTime? ReversedAtUtc { get; set; }
    public string? ReversalReason { get; set; }

    public SupplierInvoice SupplierInvoice { get; set; } = null!;
}
