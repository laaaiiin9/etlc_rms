using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Crm;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Pos;

public class Sale : BaseEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public Guid CashierShiftId { get; set; }
    public Guid CashierUserId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? PromotionId { get; set; }
    public DateTime SaleDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal LoyaltyDiscountAmount { get; set; }
    public decimal LoyaltyPointsRedeemed { get; set; }
    public decimal LoyaltyPointsEarned { get; set; }
    public decimal TaxRate { get; set; }
    public bool IsTaxInclusive { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountTendered { get; set; }
    public decimal ChangeAmount { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Completed;
    public Guid? VoidedByUserId { get; set; }
    public DateTime? VoidedAtUtc { get; set; }
    public string? VoidReason { get; set; }

    public CashierShift CashierShift { get; set; } = null!;
    public Customer? Customer { get; set; }
    public Promotion? Promotion { get; set; }
    public ICollection<SaleLine> Lines { get; set; } = new List<SaleLine>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<SaleReturn> Returns { get; set; } = new List<SaleReturn>();
}
