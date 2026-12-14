using System.Text;
using etlc_rms.contracts.Reports;
using etlc_rms.domain.Enums;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Documents;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Reports;

public interface IReportsService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken);
    Task<ReportTableDto> GenerateReportAsync(string reportType, DateTime fromUtc, DateTime toUtc, int? ownCashierUserId, CancellationToken cancellationToken);
    Task<byte[]> ExportReportPdfAsync(string reportType, DateTime fromUtc, DateTime toUtc, int? ownCashierUserId, CancellationToken cancellationToken);
}

public sealed class ReportsService : IReportsService
{
    private readonly RmsDbContext _db;
    private readonly IPdfDocumentService _pdf;

    public ReportsService(RmsDbContext db, IPdfDocumentService pdf)
    {
        _db = db;
        _pdf = pdf;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken)
    {
        var nowUtc = DateTime.UtcNow;
        var todayStartUtc = DateTime.UtcNow.Date;
        var monthStartUtc = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var sevenDaysAgoUtc = todayStartUtc.AddDays(-6);

        var validSales = _db.Sales.AsNoTracking().Where(s => s.Status != SaleStatus.Voided);

        var todaySalesList = await validSales
            .Where(s => s.SaleDateUtc >= todayStartUtc)
            .Select(s => s.TotalAmount)
            .ToListAsync(cancellationToken);

        var monthSalesTotal = await validSales
            .Where(s => s.SaleDateUtc >= monthStartUtc)
            .SumAsync(s => (decimal?)s.TotalAmount, cancellationToken) ?? 0m;

        var last7Sales = await validSales
            .Where(s => s.SaleDateUtc >= sevenDaysAgoUtc)
            .Select(s => new { s.SaleDateUtc, s.TotalAmount })
            .ToListAsync(cancellationToken);

        var dailyPoints = new List<DailySalesPointDto>();
        for (int i = 0; i < 7; i++)
        {
            var day = sevenDaysAgoUtc.AddDays(i);
            var daySales = last7Sales.Where(s => s.SaleDateUtc.Date == day.Date).ToList();
            dailyPoints.Add(new DailySalesPointDto
            {
                DateLabel = day.ToString("MMM dd"),
                TotalSales = daySales.Sum(x => x.TotalAmount),
                TransactionCount = daySales.Count
            });
        }

        var sectionSalesRaw = await _db.SaleLines
            .AsNoTracking()
            .Where(l => l.Sale.Status != SaleStatus.Voided && l.Sale.SaleDateUtc >= monthStartUtc)
            .Select(l => new
            {
                SectionName = l.Product.Category.Name,
                l.LineTotal,
                l.Quantity
            })
            .ToListAsync(cancellationToken);

        var salesBySection = sectionSalesRaw
            .GroupBy(x => x.SectionName)
            .Select(g => new SectionSalesDto
            {
                SectionName = g.Key,
                TotalSales = g.Sum(x => x.LineTotal),
                UnitsSold = (int)Math.Truncate(g.Sum(x => x.Quantity))
            })
            .OrderByDescending(x => x.TotalSales)
            .ToList();

        var productsWithStock = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Category)
            .Include(p => p.StockBalance)
            .ToListAsync(cancellationToken);

        var lowItems = productsWithStock
            .Select(p =>
            {
                var qty = p.StockBalance?.QuantityOnHand ?? 0m;
                var status = qty <= 0m ? "Out of Stock" : (qty <= p.ReorderLevel ? "Low Stock" : "In Stock");
                return new LowStockItemDto
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    SectionName = p.Category?.Name ?? string.Empty,
                    QuantityOnHand = qty,
                    ReorderLevel = p.ReorderLevel,
                    UnitOfMeasure = p.UnitOfMeasure,
                    StockStatus = status
                };
            })
            .Where(x => x.StockStatus != "In Stock")
            .OrderBy(x => x.QuantityOnHand)
            .ToList();

        var pendingPoCount = await _db.PurchaseOrders.CountAsync(p => p.Status == PurchaseOrderStatus.Submitted, cancellationToken);
        var pendingAdjCount = await _db.StockAdjustments.CountAsync(a => a.Status == StockAdjustmentStatus.PendingApproval, cancellationToken);

        var unpaidPayables = await _db.SupplierInvoices
            .AsNoTracking()
            .Where(i => i.Status != SupplierInvoiceStatus.Paid)
            .SumAsync(i => (decimal?)i.BalanceAmount, cancellationToken) ?? 0m;

        var monthExpenses = await _db.Expenses
            .AsNoTracking()
            .Where(e => e.Status == DisbursementStatus.Posted && e.ExpenseDateUtc >= monthStartUtc)
            .SumAsync(e => (decimal?)e.Amount, cancellationToken) ?? 0m;

        var recentSales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Customer)
            .OrderByDescending(s => s.SaleDateUtc)
            .Take(12)
            .Select(s => new RecentSaleItemDto
            {
                SaleId = s.Id,
                ReceiptNumber = s.ReceiptNumber,
                SaleDateUtc = s.SaleDateUtc,
                CustomerName = s.Customer != null ? (s.Customer.FirstName + " " + s.Customer.LastName).Trim() : "Walk-in",
                TotalAmount = s.TotalAmount,
                Status = s.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto
        {
            TodaySales = todaySalesList.Sum(),
            TodayTransactions = todaySalesList.Count,
            MonthSales = monthSalesTotal,
            LowStockCount = lowItems.Count(x => x.StockStatus == "Low Stock"),
            OutOfStockCount = lowItems.Count(x => x.StockStatus == "Out of Stock"),
            PendingApprovalsCount = pendingPoCount + pendingAdjCount,
            UnpaidPayablesTotal = unpaidPayables,
            MonthExpensesTotal = monthExpenses,
            Last7DaysSales = dailyPoints,
            SalesBySection = salesBySection,
            LowStockItems = lowItems.Take(20).ToList(),
            RecentSales = recentSales
        };
    }

    public async Task<ReportTableDto> GenerateReportAsync(
        string reportType,
        DateTime fromUtc,
        DateTime toUtc,
        int? ownCashierUserId,
        CancellationToken cancellationToken)
    {
        var key = (reportType ?? "sales").Trim().ToLowerInvariant();
        var period = $"{fromUtc.ToLocalTime():yyyy-MM-dd} to {toUtc.ToLocalTime():yyyy-MM-dd}";

        switch (key)
        {
            case "sales":
                return await BuildSalesReportAsync(fromUtc, toUtc, ownCashierUserId, period, cancellationToken);
            case "inventory":
                return await BuildInventoryReportAsync(cancellationToken);
            case "customers":
                return await BuildCustomerReportAsync(cancellationToken);
            case "purchasing":
                return await BuildPurchasingReportAsync(fromUtc, toUtc, period, cancellationToken);
            case "financial":
                return await BuildFinancialReportAsync(fromUtc, toUtc, period, cancellationToken);
            case "shifts":
                return await BuildShiftReportAsync(fromUtc, toUtc, period, cancellationToken);
            default:
                throw new ArgumentException($"Unknown report type '{reportType}'.");
        }
    }

    public async Task<byte[]> ExportReportPdfAsync(
        string reportType,
        DateTime fromUtc,
        DateTime toUtc,
        int? ownCashierUserId,
        CancellationToken cancellationToken)
    {
        var table = await GenerateReportAsync(reportType, fromUtc, toUtc, ownCashierUserId, cancellationToken);
        var lines = new List<string>
        {
            table.SummaryText,
            new string('-', 88),
            string.Join(" | ", table.Columns)
        };
        lines.Add(new string('-', 88));

        foreach (var row in table.Rows)
        {
            var line = string.Join(" | ", row);
            if (line.Length > 92) line = line.Substring(0, 89) + "...";
            lines.Add(line);
        }

        if (table.Rows.Count == 0)
        {
            lines.Add("No records found for the selected period.");
        }

        return _pdf.GenerateTextReportPdf(table.ReportTitle, table.Subtitle, lines);
    }

    private async Task<ReportTableDto> BuildSalesReportAsync(DateTime fromUtc, DateTime toUtc, int? ownCashierUserId, string period, CancellationToken ct)
    {
        var query = _db.Sales.AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.CashierShift)
            .Where(s => s.SaleDateUtc >= fromUtc && s.SaleDateUtc <= toUtc);

        if (ownCashierUserId.HasValue)
        {
            query = query.Where(s => s.CashierShift.CashierUserId == ownCashierUserId.Value);
        }

        var items = await query.OrderByDescending(s => s.SaleDateUtc).ToListAsync(ct);
        var valid = items.Where(s => s.Status != SaleStatus.Voided).ToList();

        var dto = new ReportTableDto
        {
            ReportTitle = "Sales Summary Report",
            Subtitle = "Period: " + period,
            SummaryText = $"Transactions: {valid.Count} | Gross Sales: PHP {valid.Sum(s => s.TotalAmount):N2} | Discounts: PHP {valid.Sum(s => s.DiscountAmount):N2} | VAT: PHP {valid.Sum(s => s.TaxAmount):N2}",
            Columns = new List<string> { "Receipt #", "Date", "Customer", "Subtotal", "Discount", "Tax", "Total", "Status" }
        };

        foreach (var s in items)
        {
            dto.Rows.Add(new List<string>
            {
                s.ReceiptNumber,
                s.SaleDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                s.Customer != null ? (s.Customer.FirstName + " " + s.Customer.LastName).Trim() : "Walk-in",
                s.Subtotal.ToString("N2"),
                s.DiscountAmount.ToString("N2"),
                s.TaxAmount.ToString("N2"),
                s.TotalAmount.ToString("N2"),
                s.Status.ToString()
            });
        }

        return dto;
    }

    private async Task<ReportTableDto> BuildInventoryReportAsync(CancellationToken ct)
    {
        var items = await _db.Products.AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Category)
            .Include(p => p.StockBalance)
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToListAsync(ct);

        decimal totalValue = 0m;
        int lowCount = 0;

        var dto = new ReportTableDto
        {
            ReportTitle = "Inventory Valuation & Stock Report",
            Subtitle = "As of " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Columns = new List<string> { "ID", "Product", "Section", "On Hand", "Reorder", "Avg Cost", "Stock Value", "Status" }
        };

        foreach (var p in items)
        {
            var qty = p.StockBalance?.QuantityOnHand ?? 0m;
            var cost = p.StockBalance?.AverageUnitCost ?? p.AverageCost;
            var value = decimal.Round(qty * cost, 2);
            totalValue += value;
            var status = qty <= 0m ? "Out of Stock" : (qty <= p.ReorderLevel ? "Low Stock" : "In Stock");
            if (status != "In Stock") lowCount++;

            dto.Rows.Add(new List<string>
            {
                p.Id.ToString(),
                p.Name,
                p.Category?.Name ?? string.Empty,
                qty.ToString("N0"),
                p.ReorderLevel.ToString("N0"),
                cost.ToString("N2"),
                value.ToString("N2"),
                status
            });
        }

        dto.SummaryText = $"Active Products: {items.Count} | Low/Out of Stock: {lowCount} | Total Inventory Value: PHP {totalValue:N2}";
        return dto;
    }

    private async Task<ReportTableDto> BuildCustomerReportAsync(CancellationToken ct)
    {
        var customers = await _db.Customers.AsNoTracking()
            .Include(c => c.LoyaltyAccount)
            .OrderBy(c => c.LastName)
            .ToListAsync(ct);

        var stats = await _db.Sales.AsNoTracking()
            .Where(s => s.CustomerId.HasValue && s.Status != SaleStatus.Voided)
            .GroupBy(s => s.CustomerId!.Value)
            .Select(g => new { CustomerId = g.Key, TotalSpent = g.Sum(s => s.TotalAmount), Visits = g.Count() })
            .ToDictionaryAsync(x => x.CustomerId, ct);

        var dto = new ReportTableDto
        {
            ReportTitle = "Customer & Loyalty Report",
            Subtitle = "As of " + DateTime.Now.ToString("yyyy-MM-dd"),
            SummaryText = $"Registered Customers: {customers.Count} | Total Points Balance: {customers.Sum(c => c.LoyaltyAccount?.PointsBalance ?? 0m):N2}",
            Columns = new List<string> { "Customer #", "Name", "Phone", "Visits", "Total Spent", "Points Balance", "Status" }
        };

        foreach (var c in customers)
        {
            stats.TryGetValue(c.Id, out var st);
            dto.Rows.Add(new List<string>
            {
                c.CustomerNumber,
                (c.FirstName + " " + c.LastName).Trim(),
                c.Phone ?? "-",
                (st?.Visits ?? 0).ToString(),
                (st?.TotalSpent ?? 0m).ToString("N2"),
                (c.LoyaltyAccount?.PointsBalance ?? 0m).ToString("N2"),
                c.IsActive ? "Active" : "Inactive"
            });
        }

        return dto;
    }

    private async Task<ReportTableDto> BuildPurchasingReportAsync(DateTime fromUtc, DateTime toUtc, string period, CancellationToken ct)
    {
        var orders = await _db.PurchaseOrders.AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Lines)
            .Where(p => p.OrderDateUtc >= fromUtc && p.OrderDateUtc <= toUtc)
            .OrderByDescending(p => p.OrderDateUtc)
            .ToListAsync(ct);

        var dto = new ReportTableDto
        {
            ReportTitle = "Purchasing Summary Report",
            Subtitle = "Period: " + period,
            SummaryText = $"Purchase Orders: {orders.Count} | Total Ordered Value: PHP {orders.Sum(p => p.TotalAmount):N2}",
            Columns = new List<string> { "PO #", "Order Date", "Supplier", "Lines", "Total Amount", "Status" }
        };

        foreach (var po in orders)
        {
            dto.Rows.Add(new List<string>
            {
                po.OrderNumber,
                po.OrderDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                po.Supplier?.Name ?? string.Empty,
                po.Lines.Count.ToString(),
                po.TotalAmount.ToString("N2"),
                po.Status.ToString()
            });
        }

        return dto;
    }

    private async Task<ReportTableDto> BuildFinancialReportAsync(DateTime fromUtc, DateTime toUtc, string period, CancellationToken ct)
    {
        var salesTotal = await _db.Sales.AsNoTracking()
            .Where(s => s.Status != SaleStatus.Voided && s.SaleDateUtc >= fromUtc && s.SaleDateUtc <= toUtc)
            .SumAsync(s => (decimal?)s.TotalAmount, ct) ?? 0m;

        var payments = await _db.Disbursements.AsNoTracking()
            .Include(d => d.SupplierInvoice)
                .ThenInclude(i => i.Supplier)
            .Where(d => d.Status == DisbursementStatus.Posted && d.PaymentDateUtc >= fromUtc && d.PaymentDateUtc <= toUtc)
            .ToListAsync(ct);

        var expenses = await _db.Expenses.AsNoTracking()
            .Include(e => e.ExpenseCategory)
            .Where(e => e.Status == DisbursementStatus.Posted && e.ExpenseDateUtc >= fromUtc && e.ExpenseDateUtc <= toUtc)
            .ToListAsync(ct);

        var totalPaid = payments.Sum(p => p.Amount);
        var totalExp = expenses.Sum(e => e.Amount);
        var netCashFlow = salesTotal - totalPaid - totalExp;

        var dto = new ReportTableDto
        {
            ReportTitle = "Payables, Expenses & Cash Flow Report",
            Subtitle = "Period: " + period,
            SummaryText = $"Sales: PHP {salesTotal:N2} | Supplier Payments: PHP {totalPaid:N2} | Expenses: PHP {totalExp:N2} | Net: PHP {netCashFlow:N2}",
            Columns = new List<string> { "Date", "Type", "Reference #", "Payee / Supplier", "Category / Invoice", "Method", "Amount" }
        };

        foreach (var p in payments)
        {
            dto.Rows.Add(new List<string>
            {
                p.PaymentDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                "Supplier Payment",
                p.DisbursementNumber,
                p.SupplierInvoice?.Supplier?.Name ?? "-",
                p.SupplierInvoice?.InvoiceNumber ?? "-",
                p.PaymentMethod.ToString(),
                p.Amount.ToString("N2")
            });
        }

        foreach (var e in expenses)
        {
            dto.Rows.Add(new List<string>
            {
                e.ExpenseDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                "Expense",
                e.ExpenseNumber,
                e.Payee ?? "-",
                e.ExpenseCategory?.Name ?? "-",
                e.PaymentMethod.ToString(),
                e.Amount.ToString("N2")
            });
        }

        return dto;
    }

    private async Task<ReportTableDto> BuildShiftReportAsync(DateTime fromUtc, DateTime toUtc, string period, CancellationToken ct)
    {
        var shifts = await _db.CashierShifts.AsNoTracking()
            .Where(s => s.OpenedAtUtc >= fromUtc && s.OpenedAtUtc <= toUtc)
            .OrderByDescending(s => s.OpenedAtUtc)
            .ToListAsync(ct);

        var userIds = shifts.Select(s => s.CashierUserId).Distinct().ToList();
        var userNames = await _db.Users.IgnoreQueryFilters().AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, ct);

        var dto = new ReportTableDto
        {
            ReportTitle = "Cashier Shift Variance Report",
            Subtitle = "Period: " + period,
            SummaryText = $"Shifts: {shifts.Count} | Total Variance: PHP {shifts.Sum(s => s.CashVariance ?? 0m):N2}",
            Columns = new List<string> { "Shift #", "Cashier", "Opened", "Opening Cash", "Expected Cash", "Counted Cash", "Variance", "Status" }
        };

        foreach (var s in shifts)
        {
            userNames.TryGetValue(s.CashierUserId, out var cashierName);
            dto.Rows.Add(new List<string>
            {
                s.ShiftNumber,
                cashierName ?? ("User #" + s.CashierUserId),
                s.OpenedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                s.OpeningCash.ToString("N2"),
                s.ExpectedCash.ToString("N2"),
                s.CountedCash.HasValue ? s.CountedCash.Value.ToString("N2") : "-",
                s.CashVariance.HasValue ? s.CashVariance.Value.ToString("N2") : "-",
                s.Status.ToString()
            });
        }

        return dto;
    }
}
