using etlc_rms.domain.Common;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Crm;

public class CustomerTicket : BaseEntity
{
    public string TicketNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public CustomerTicketType Type { get; set; } = CustomerTicketType.Inquiry;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CustomerTicketStatus Status { get; set; } = CustomerTicketStatus.Open;
    public string? ResolutionNotes { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public int? ResolvedByUserId { get; set; }
}
