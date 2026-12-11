using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Crm;

public class Customer : BaseEntity
{
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool ContactConsent { get; set; }
    public DateTime? ConsentRecordedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public LoyaltyAccount? LoyaltyAccount { get; set; }
}
