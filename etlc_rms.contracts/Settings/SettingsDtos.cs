namespace etlc_rms.contracts.Settings
{
    public class StoreSettingDto
    {
        public int Id { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string TaxId { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencySymbol { get; set; }
        public decimal TaxRatePercent { get; set; }
        public bool IsTaxInclusive { get; set; }
        public bool IsTaxAuthorityRegistered { get; set; }
        public string ReceiptHeaderText { get; set; }
        public string ReceiptFooterText { get; set; }
        public string DefaultPrinterName { get; set; }
        public decimal LoyaltyEarnAmountPerPoint { get; set; }
        public decimal LoyaltyPointValue { get; set; }
        public decimal StockAdjustmentApprovalThreshold { get; set; }
    }

    public class UpdateStoreSettingRequest
    {
        public string StoreName { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string TaxId { get; set; }
        public decimal TaxRatePercent { get; set; }
        public bool IsTaxInclusive { get; set; }
        public bool IsTaxAuthorityRegistered { get; set; }
        public string ReceiptHeaderText { get; set; }
        public string ReceiptFooterText { get; set; }
        public string DefaultPrinterName { get; set; }
        public decimal LoyaltyEarnAmountPerPoint { get; set; }
        public decimal LoyaltyPointValue { get; set; }
        public decimal StockAdjustmentApprovalThreshold { get; set; }
    }
}
