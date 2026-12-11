using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Pos;

public class Payment : BaseEntity
{
    public Guid SaleId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime PaidAtUtc { get; set; } = DateTime.UtcNow;

    public Sale Sale { get; set; } = null!;
}
