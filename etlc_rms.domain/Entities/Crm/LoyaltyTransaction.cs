using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Crm;

public class LoyaltyTransaction : BaseEntity
{
    public Guid LoyaltyAccountId { get; set; }
    public LoyaltyTransactionType TransactionType { get; set; }
    public decimal PointsDelta { get; set; }
    public decimal BalanceAfter { get; set; }
    public Guid? ReferenceSaleId { get; set; }
    public string? Reason { get; set; }
    public Guid? ApprovedByUserId { get; set; }

    public LoyaltyAccount LoyaltyAccount { get; set; } = null!;
}
