using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Disbursement;

public class Expense : BaseEntity
{
    public string ExpenseNumber { get; set; } = string.Empty;
    public Guid ExpenseCategoryId { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Payee { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid? AttachmentId { get; set; }
    public DisbursementStatus Status { get; set; } = DisbursementStatus.Posted;
    public Guid? ReversedByUserId { get; set; }
    public DateTime? ReversedAtUtc { get; set; }
    public string? ReversalReason { get; set; }

    public ExpenseCategory ExpenseCategory { get; set; } = null!;
    public Attachment? Attachment { get; set; }
}
