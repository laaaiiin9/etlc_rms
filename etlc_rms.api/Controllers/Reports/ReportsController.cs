using System.Security.Claims;
using etlc_rms.api.Authorization;
using etlc_rms.api.Services.Reports;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace etlc_rms.api.Controllers.Reports;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Manager,Supervisor")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportsService _reports;

    public ReportsController(IReportsService reports)
    {
        _reports = reports;
    }

    [HttpGet("dashboard")]
    [HasPermission(Permissions.Dashboard.View)]
    public async Task<ActionResult<ApiResponse<DashboardSummaryDto>>> GetDashboard(CancellationToken cancellationToken)
    {
        var result = await _reports.GetDashboardSummaryAsync(cancellationToken);
        return Ok(ApiResponse<DashboardSummaryDto>.Ok(result));
    }

    [HttpGet("{reportType}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<ReportTableDto>>> GetReport(
        string reportType,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        var (allowed, ownUserId) = CheckReportAccess(reportType);
        if (!allowed) return Forbid();

        var from = fromUtc ?? DateTime.UtcNow.Date.AddDays(-30);
        var to = toUtc ?? DateTime.UtcNow;

        var result = await _reports.GenerateReportAsync(reportType, from, to, ownUserId, cancellationToken);
        return Ok(ApiResponse<ReportTableDto>.Ok(result));
    }

    [HttpGet("{reportType}/pdf")]
    [Authorize]
    public async Task<IActionResult> ExportPdf(
        string reportType,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        var (allowed, ownUserId) = CheckReportAccess(reportType);
        if (!allowed) return Forbid();

        var from = fromUtc ?? DateTime.UtcNow.Date.AddDays(-30);
        var to = toUtc ?? DateTime.UtcNow;

        var bytes = await _reports.ExportReportPdfAsync(reportType, from, to, ownUserId, cancellationToken);
        return File(bytes, "application/pdf", $"ETLC_RMS_{reportType}_report.pdf");
    }

    private (bool Allowed, int? OwnCashierUserId) CheckReportAccess(string reportType)
    {
        var perms = new HashSet<string>(
            User.FindAll("perm").Select(c => c.Value),
            StringComparer.OrdinalIgnoreCase);

        var key = (reportType ?? string.Empty).Trim().ToLowerInvariant();
        if (key == "sales")
        {
            if (perms.Contains(Permissions.Reports.Sales)) return (true, null);
            if (perms.Contains(Permissions.Reports.OwnSales))
            {
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid);
                return (true, uid);
            }
            return (false, null);
        }
        if (key == "inventory") return (perms.Contains(Permissions.Reports.Inventory), null);
        if (key == "customers") return (perms.Contains(Permissions.Reports.Sales) || perms.Contains(Permissions.Customers.View), null);
        if (key == "purchasing") return (perms.Contains(Permissions.Reports.Operational) || perms.Contains(Permissions.PurchaseOrders.View), null);
        if (key == "financial") return (perms.Contains(Permissions.Reports.Financial), null);
        if (key == "shifts") return (perms.Contains(Permissions.Reports.Operational) || perms.Contains(Permissions.Shifts.ViewAll), null);
        return (false, null);
    }
}
