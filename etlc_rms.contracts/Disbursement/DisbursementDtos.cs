using System;

namespace etlc_rms.contracts.Disbursement
{
    public class SupplierInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string OrderNumber { get; set; }
        public int? GoodsReceiptId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime InvoiceDateUtc { get; set; }
        public DateTime DueDateUtc { get; set; }
        public decimal InvoicedAmount { get; set; }
        public decimal AcceptedPayableAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public bool HasMatchDiscrepancy { get; set; }
        public string DiscrepancyNotes { get; set; }
        public string Status { get; set; }
    }

    public class CreateSupplierInvoiceRequest
    {
        public string InvoiceNumber { get; set; }
        public int SupplierId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? GoodsReceiptId { get; set; }
        public DateTime InvoiceDateUtc { get; set; }
        public DateTime? DueDateUtc { get; set; }
        public decimal InvoicedAmount { get; set; }
        public string DiscrepancyNotes { get; set; }
    }

    public class DisbursementDto
    {
        public int Id { get; set; }
        public string DisbursementNumber { get; set; }
        public int SupplierInvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string SupplierName { get; set; }
        public DateTime PaymentDateUtc { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public DateTime? ReversedAtUtc { get; set; }
        public string ReversalReason { get; set; }
    }

    public class CreateDisbursementRequest
    {
        public int SupplierInvoiceId { get; set; }
        public DateTime? PaymentDateUtc { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
    }

    public class ReverseDisbursementRequest
    {
        public string Reason { get; set; }
    }

    public class ExpenseCategoryDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class ExpenseDto
    {
        public int Id { get; set; }
        public string ExpenseNumber { get; set; }
        public int ExpenseCategoryId { get; set; }
        public string ExpenseCategoryName { get; set; }
        public DateTime ExpenseDateUtc { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Payee { get; set; }
        public string Description { get; set; }
        public int? AttachmentId { get; set; }
        public string AttachmentFileName { get; set; }
        public string Status { get; set; }
        public DateTime? ReversedAtUtc { get; set; }
        public string ReversalReason { get; set; }
    }

    public class CreateExpenseRequest
    {
        public int ExpenseCategoryId { get; set; }
        public DateTime? ExpenseDateUtc { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Payee { get; set; }
        public string Description { get; set; }
        public int? AttachmentId { get; set; }
    }

    public class AttachmentDto
    {
        public int Id { get; set; }
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long FileSizeBytes { get; set; }
        public string Sha256Hash { get; set; }
    }
}
