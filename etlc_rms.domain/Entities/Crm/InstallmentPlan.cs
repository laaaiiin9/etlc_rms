using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Crm;

public class InstallmentPlan : BaseEntity
{
    public string PlanNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int? SaleId { get; set; }
    public string ProductDescription { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DownPayment { get; set; }
    public decimal FinancedAmount { get; set; }
    public decimal InterestRatePercent { get; set; }
    public int TermMonths { get; set; } = 6;
    public decimal MonthlyAmortization { get; set; }
    public decimal RemainingBalance { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime NextDueDateUtc { get; set; }
    public InstallmentPlanStatus Status { get; set; } = InstallmentPlanStatus.Active;
    public string? Notes { get; set; }

    public ICollection<InstallmentPayment> Payments { get; set; } = new List<InstallmentPayment>();
}
