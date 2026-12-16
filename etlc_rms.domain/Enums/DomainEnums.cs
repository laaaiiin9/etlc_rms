namespace etlc_rms.domain.Enums;

public enum LoyaltyTransactionType
{
    Earn = 1,
    Redeem = 2,
    Adjustment = 3,
    Reversal = 4
}

public enum DiscountType
{
    Percentage = 1,
    FixedAmount = 2
}

public enum StockMovementType
{
    GoodsReceipt = 1,
    Sale = 2,
    SaleVoid = 3,
    SaleReturn = 4,
    AdjustmentIn = 5,
    AdjustmentOut = 6
}

public enum StockAdjustmentStatus
{
    PendingApproval = 1,
    Approved = 2,
    Rejected = 3
}

public enum PurchaseOrderStatus
{
    Draft = 1,
    Submitted = 2,
    Approved = 3,
    Rejected = 4,
    Sent = 5,
    PartiallyReceived = 6,
    Received = 7,
    Closed = 8,
    Cancelled = 9
}

public enum CashierShiftStatus
{
    Open = 1,
    Closed = 2
}

public enum SaleStatus
{
    Completed = 1,
    Voided = 2,
    PartiallyReturned = 3,
    Returned = 4
}

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    EWallet = 3,
    BankTransfer = 4,
    Check = 5
}

public enum SupplierInvoiceStatus
{
    Unpaid = 1,
    PartiallyPaid = 2,
    Paid = 3
}

public enum DisbursementStatus
{
    Posted = 1,
    Reversed = 2
}

public enum SyncOperation
{
    Insert = 1,
    Update = 2,
    Delete = 3
}

public enum CustomerTicketType
{
    Inquiry = 1,
    Complaint = 2,
    Feedback = 3
}

public enum CustomerTicketStatus
{
    Open = 1,
    InProgress = 2,
    Resolved = 3,
    Closed = 4
}

public enum WarrantyStatus
{
    Active = 1,
    Claimed = 2,
    Expired = 3,
    Voided = 4
}

public enum InstallmentPlanStatus
{
    Active = 1,
    Completed = 2,
    Overdue = 3,
    Defaulted = 4,
    Cancelled = 5
}
