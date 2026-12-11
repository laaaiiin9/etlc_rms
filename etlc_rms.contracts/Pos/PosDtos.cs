using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Pos
{
    public class CashierShiftDto
    {
        public int Id { get; set; }
        public string ShiftNumber { get; set; }
        public int CashierUserId { get; set; }
        public string CashierName { get; set; }
        public DateTime OpenedAtUtc { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
        public decimal OpeningCash { get; set; }
        public decimal ExpectedCash { get; set; }
        public decimal? CountedCash { get; set; }
        public decimal? CashVariance { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class OpenShiftRequest
    {
        public decimal OpeningCash { get; set; }
        public string Notes { get; set; }
    }

    public class CloseShiftRequest
    {
        public decimal CountedCash { get; set; }
        public string Notes { get; set; }
    }

    public class CheckoutLineRequest
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class CheckoutPaymentRequest
    {
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string ReferenceNumber { get; set; }
    }

    public class CheckoutRequest
    {
        public string IdempotencyKey { get; set; }
        public int? CustomerId { get; set; }
        public int? PromotionId { get; set; }
        public decimal LoyaltyPointsToRedeem { get; set; }
        public int? HeldSaleId { get; set; }
        public List<CheckoutLineRequest> Lines { get; set; }
        public List<CheckoutPaymentRequest> Payments { get; set; }

        public CheckoutRequest()
        {
            Lines = new List<CheckoutLineRequest>();
            Payments = new List<CheckoutPaymentRequest>();
        }
    }

    public class SaleLineDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class PaymentDto
    {
        public int Id { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string ReferenceNumber { get; set; }
    }

    public class SaleDto
    {
        public int Id { get; set; }
        public string ReceiptNumber { get; set; }
        public string IdempotencyKey { get; set; }
        public int CashierShiftId { get; set; }
        public string CashierName { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime SaleDateUtc { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal LoyaltyDiscountAmount { get; set; }
        public decimal LoyaltyPointsRedeemed { get; set; }
        public decimal LoyaltyPointsEarned { get; set; }
        public decimal TaxRate { get; set; }
        public bool IsTaxInclusive { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal ChangeAmount { get; set; }
        public string Status { get; set; }
        public string StoreName { get; set; }
        public string ReceiptFooterText { get; set; }
        public bool IsTaxAuthorityRegistered { get; set; }
        public List<SaleLineDto> Lines { get; set; }
        public List<PaymentDto> Payments { get; set; }

        public SaleDto()
        {
            Lines = new List<SaleLineDto>();
            Payments = new List<PaymentDto>();
        }
    }

    public class VoidSaleRequest
    {
        public string Reason { get; set; }
        public string ApproverUsername { get; set; }
        public string ApproverPassword { get; set; }
    }

    public class SaleReturnLineRequest
    {
        public int SaleLineId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class CreateSaleReturnRequest
    {
        public string Reason { get; set; }
        public string RefundMethod { get; set; }
        public string ApproverUsername { get; set; }
        public string ApproverPassword { get; set; }
        public List<SaleReturnLineRequest> Lines { get; set; }

        public CreateSaleReturnRequest()
        {
            Lines = new List<SaleReturnLineRequest>();
        }
    }

    public class SaleReturnDto
    {
        public int Id { get; set; }
        public string ReturnNumber { get; set; }
        public int SaleId { get; set; }
        public DateTime ReturnDateUtc { get; set; }
        public string Reason { get; set; }
        public decimal RefundAmount { get; set; }
        public string RefundMethod { get; set; }
        public decimal LoyaltyPointsReversed { get; set; }
    }

    public class HoldSaleRequest
    {
        public int? CustomerId { get; set; }
        public string CartJson { get; set; }
        public string Notes { get; set; }
    }

    public class HeldSaleDto
    {
        public int Id { get; set; }
        public string ReferenceCode { get; set; }
        public int? CustomerId { get; set; }
        public string CartJson { get; set; }
        public string Notes { get; set; }
        public DateTime HeldAtUtc { get; set; }
    }
}
