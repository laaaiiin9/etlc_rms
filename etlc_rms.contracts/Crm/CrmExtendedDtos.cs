using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Crm
{
    public class CustomerTicketDto
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Type { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string ResolutionNotes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? ResolvedAtUtc { get; set; }
    }

    public class CreateCustomerTicketRequest
    {
        public int CustomerId { get; set; }
        public string Type { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
    }

    public class UpdateCustomerTicketStatusRequest
    {
        public string Status { get; set; }
        public string ResolutionNotes { get; set; }
    }

    public class WarrantyRecordDto
    {
        public int Id { get; set; }
        public string WarrantyNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? SaleId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string SerialNumber { get; set; }
        public DateTime PurchaseDateUtc { get; set; }
        public int WarrantyMonths { get; set; }
        public DateTime ExpiryDateUtc { get; set; }
        public string Status { get; set; }
        public string ClaimNotes { get; set; }
        public DateTime? ClaimedAtUtc { get; set; }
    }

    public class CreateWarrantyRecordRequest
    {
        public int CustomerId { get; set; }
        public int? SaleId { get; set; }
        public int ProductId { get; set; }
        public string SerialNumber { get; set; }
        public DateTime PurchaseDateUtc { get; set; }
        public int WarrantyMonths { get; set; }
    }

    public class UpdateWarrantyStatusRequest
    {
        public string Status { get; set; }
        public string ClaimNotes { get; set; }
    }

    public class InstallmentPaymentDto
    {
        public int Id { get; set; }
        public int InstallmentPlanId { get; set; }
        public string ReceiptNumber { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime PaidAtUtc { get; set; }
        public string Notes { get; set; }
    }

    public class InstallmentPlanDto
    {
        public int Id { get; set; }
        public string PlanNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? SaleId { get; set; }
        public string ProductDescription { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DownPayment { get; set; }
        public decimal FinancedAmount { get; set; }
        public decimal InterestRatePercent { get; set; }
        public int TermMonths { get; set; }
        public decimal MonthlyAmortization { get; set; }
        public decimal RemainingBalance { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime NextDueDateUtc { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public List<InstallmentPaymentDto> Payments { get; set; }

        public InstallmentPlanDto()
        {
            Payments = new List<InstallmentPaymentDto>();
        }
    }

    public class CreateInstallmentPlanRequest
    {
        public int CustomerId { get; set; }
        public int? SaleId { get; set; }
        public string ProductDescription { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DownPayment { get; set; }
        public decimal InterestRatePercent { get; set; }
        public int TermMonths { get; set; }
        public DateTime StartDateUtc { get; set; }
        public string Notes { get; set; }
    }

    public class RecordInstallmentPaymentRequest
    {
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
    }
}
