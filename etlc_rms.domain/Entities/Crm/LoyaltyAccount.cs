using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Crm;

public class LoyaltyAccount : BaseEntity
{
    public Guid CustomerId { get; set; }
    public decimal PointsBalance { get; set; }
    public decimal LifetimePointsEarned { get; set; }
    public decimal LifetimePointsRedeemed { get; set; }

    public Customer Customer { get; set; } = null!;
    public ICollection<LoyaltyTransaction> Transactions { get; set; } = new List<LoyaltyTransaction>();
}
