using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Reports
{
    public class DashboardSummaryDto
    {
        public decimal TodaySales { get; set; }
        public int TodayTransactions { get; set; }
        public decimal MonthSales { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int PendingApprovalsCount { get; set; }
        public decimal UnpaidPayablesTotal { get; set; }
        public decimal MonthExpensesTotal { get; set; }
        public List<DailySalesPointDto> Last7DaysSales { get; set; }
        public List<SectionSalesDto> SalesBySection { get; set; }
        public List<LowStockItemDto> LowStockItems { get; set; }
        public List<RecentSaleItemDto> RecentSales { get; set; }

        public DashboardSummaryDto()
        {
            Last7DaysSales = new List<DailySalesPointDto>();
            SalesBySection = new List<SectionSalesDto>();
            LowStockItems = new List<LowStockItemDto>();
            RecentSales = new List<RecentSaleItemDto>();
        }
    }

    public class DailySalesPointDto
    {
        public string DateLabel { get; set; }
        public decimal TotalSales { get; set; }
        public int TransactionCount { get; set; }
    }

    public class SectionSalesDto
    {
        public string SectionName { get; set; }
        public decimal TotalSales { get; set; }
        public int UnitsSold { get; set; }
    }

    public class LowStockItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string SectionName { get; set; }
        public decimal QuantityOnHand { get; set; }
        public decimal ReorderLevel { get; set; }
        public string UnitOfMeasure { get; set; }
        public string StockStatus { get; set; }
    }

    public class RecentSaleItemDto
    {
        public int SaleId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime SaleDateUtc { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class ReportTableDto
    {
        public string ReportTitle { get; set; }
        public string Subtitle { get; set; }
        public string SummaryText { get; set; }
        public List<string> Columns { get; set; }
        public List<List<string>> Rows { get; set; }

        public ReportTableDto()
        {
            Columns = new List<string>();
            Rows = new List<List<string>>();
        }
    }
}
