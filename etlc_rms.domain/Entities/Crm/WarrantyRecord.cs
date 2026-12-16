using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Inventory;
using etlc_rms.domain.Enums;

namespace etlc_rms.domain.Entities.Crm;

public class WarrantyRecord : BaseEntity
{
    public string WarrantyNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int? SaleId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime PurchaseDateUtc { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public DateTime ExpiryDateUtc { get; set; }
    public WarrantyStatus Status { get; set; } = WarrantyStatus.Active;
    public string? ClaimNotes { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }
}
