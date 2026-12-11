using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Settings;

public class StoreSetting : BaseEntity
{
    public string StoreName { get; set; } = "ETLC Retail Store";
    public string? BranchName { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? TaxId { get; set; }
    public string CurrencyCode { get; set; } = "PHP";
    public string CurrencySymbol { get; set; } = "₱";
    public decimal TaxRatePercent { get; set; } = 12.00m;
    public bool IsTaxInclusive { get; set; } = true;
    public bool IsTaxAuthorityRegistered { get; set; }
    public string? ReceiptHeaderText { get; set; }
    public string? ReceiptFooterText { get; set; } = "THIS IS NOT AN OFFICIAL RECEIPT";
    public string? DefaultPrinterName { get; set; }
    public decimal LoyaltyEarnAmountPerPoint { get; set; } = 100.00m;
    public decimal LoyaltyPointValue { get; set; } = 1.00m;
    public decimal StockAdjustmentApprovalThreshold { get; set; } = 5000.00m;
}
