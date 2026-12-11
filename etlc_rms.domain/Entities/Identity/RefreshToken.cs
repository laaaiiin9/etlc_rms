using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Identity;

public class RefreshToken
{
    public Guid Id { get; set; } = SequentialGuid.NewGuid();
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? ReplacedByTokenId { get; set; }
    public string? RevokedReason { get; set; }

    public User User { get; set; } = null!;
}
