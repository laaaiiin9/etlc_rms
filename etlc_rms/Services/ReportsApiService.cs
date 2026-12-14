using System;
using System.Threading.Tasks;
using etlc_rms.contracts.Reports;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class ReportsApiService
    {
        private readonly ApiClient _client;

        public ReportsApiService(ApiClient client)
        {
            _client = client;
        }

        public async Task<DashboardSummaryDto> GetDashboardAsync()
        {
            var resp = await _client.GetAsync<DashboardSummaryDto>("api/reports/dashboard");
            return resp.Data ?? new DashboardSummaryDto();
        }

        public async Task<ReportTableDto> GetReportAsync(string reportType, DateTime fromUtc, DateTime toUtc)
        {
            string url = string.Format(
                "api/reports/{0}?fromUtc={1}&toUtc={2}",
                Uri.EscapeDataString(reportType),
                Uri.EscapeDataString(fromUtc.ToString("O")),
                Uri.EscapeDataString(toUtc.ToString("O")));
            var resp = await _client.GetAsync<ReportTableDto>(url);
            return resp.Data ?? new ReportTableDto();
        }

        public Task<byte[]> DownloadReportPdfAsync(string reportType, DateTime fromUtc, DateTime toUtc)
        {
            string url = string.Format(
                "api/reports/{0}/pdf?fromUtc={1}&toUtc={2}",
                Uri.EscapeDataString(reportType),
                Uri.EscapeDataString(fromUtc.ToString("O")),
                Uri.EscapeDataString(toUtc.ToString("O")));
            return _client.GetBytesAsync(url);
        }
    }
}
