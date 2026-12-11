using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Crm
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get { return (FirstName + " " + LastName).Trim(); } }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool ContactConsent { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string Notes { get; set; }
        public decimal PointsBalance { get; set; }
        public decimal TotalSpent { get; set; }
        public int VisitCount { get; set; }
        public DateTime? LastVisitUtc { get; set; }
    }

    public class SaveCustomerRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool ContactConsent { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string Notes { get; set; }
    }

    public class LoyaltyTransactionDto
    {
        public int Id { get; set; }
        public string TransactionType { get; set; }
        public decimal PointsDelta { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class AdjustLoyaltyRequest
    {
        public decimal PointsDelta { get; set; }
        public string Reason { get; set; }
    }

    public class CustomerPurchaseSummaryDto
    {
        public int SaleId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime SaleDateUtc { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class CustomerProfileDto
    {
        public CustomerDto Customer { get; set; }
        public List<CustomerPurchaseSummaryDto> Purchases { get; set; }
        public List<LoyaltyTransactionDto> LoyaltyHistory { get; set; }

        public CustomerProfileDto()
        {
            Purchases = new List<CustomerPurchaseSummaryDto>();
            LoyaltyHistory = new List<LoyaltyTransactionDto>();
        }
    }

    public class PromotionDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MinimumPurchaseAmount { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }
        public bool IsActive { get; set; }
    }

    public class SavePromotionRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MinimumPurchaseAmount { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }
        public bool IsActive { get; set; }
    }
}
