using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Reports;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Reports
{
    public partial class ReportsView : UserControl, IModuleView
    {
        private ReportsApiService _reportsService;
        private Session _session;
        private Action<string, ToastTone> _showToast;
        private ReportTableDto _currentReport;

        public ReportsView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvReport);
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        public string PageTitle
        {
            get { return "Reports"; }
        }

        public void Initialize(ReportsApiService reportsService, Session session, Action<string, ToastTone> showToast)
        {
            _reportsService = reportsService;
            _session = session;
            _showToast = showToast;
            PopulateAvailableReports();
        }

        private void PopulateAvailableReports()
        {
            var items = new List<ReportOption>();
            if (_session == null || _session.HasAnyPermission(Permissions.Reports.Sales, Permissions.Reports.OwnSales))
                items.Add(new ReportOption("sales", "Sales Summary"));
            if (_session == null || _session.HasPermission(Permissions.Reports.Inventory))
                items.Add(new ReportOption("inventory", "Inventory Valuation & Stock"));
            if (_session == null || _session.HasAnyPermission(Permissions.Reports.Sales, Permissions.Customers.View))
                items.Add(new ReportOption("customers", "Customer & Loyalty"));
            if (_session == null || _session.HasAnyPermission(Permissions.Reports.Operational, Permissions.PurchaseOrders.View))
                items.Add(new ReportOption("purchasing", "Purchasing Summary"));
            if (_session == null || _session.HasPermission(Permissions.Reports.Financial))
                items.Add(new ReportOption("financial", "Payables, Expenses & Cash Flow"));
            if (_session == null || _session.HasAnyPermission(Permissions.Reports.Operational, Permissions.Shifts.ViewAll))
                items.Add(new ReportOption("shifts", "Cashier Shift Variance"));

            cmbReportType.DataSource = items;
            cmbReportType.DisplayMember = "Label";
            cmbReportType.ValueMember = "Key";
            if (items.Count > 0) cmbReportType.SelectedIndex = 0;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _reportsService == null) return;
            if (cmbReportType.SelectedItem == null) return;
            await GenerateCurrentReportAsync();
        }

        private async Task GenerateCurrentReportAsync()
        {
            var opt = cmbReportType.SelectedItem as ReportOption;
            if (opt == null || _reportsService == null) return;

            loadingOverlay.ShowLoading("Generating " + opt.Label + "...");
            try
            {
                DateTime fromUtc = dtpFrom.Value.Date.ToUniversalTime();
                DateTime toUtc = dtpTo.Value.Date.AddDays(1).AddSeconds(-1).ToUniversalTime();

                _currentReport = await _reportsService.GetReportAsync(opt.Key, fromUtc, toUtc);
                lblSummary.Text = _currentReport.SummaryText ?? string.Empty;

                dgvReport.Columns.Clear();
                dgvReport.Rows.Clear();
                foreach (var col in _currentReport.Columns)
                {
                    dgvReport.Columns.Add("col_" + dgvReport.Columns.Count, col);
                }
                foreach (var row in _currentReport.Rows)
                {
                    dgvReport.Rows.Add(row.ToArray());
                }

                btnExportCsv.Enabled = true;
                btnExportPdf.Enabled = true;
            }
            catch (ApiException ex)
            {
                if (_showToast != null) _showToast(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            await GenerateCurrentReportAsync();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_currentReport == null) return;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = (_currentReport.ReportTitle ?? "Report").Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine(string.Join(",", EscapeCsvRow(_currentReport.Columns)));
                    foreach (var row in _currentReport.Rows)
                    {
                        sb.AppendLine(string.Join(",", EscapeCsvRow(row)));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    if (_showToast != null) _showToast("Report exported to CSV.", ToastTone.Success);
                }
            }
        }

        private static List<string> EscapeCsvRow(List<string> values)
        {
            var escaped = new List<string>(values.Count);
            foreach (var v in values)
            {
                string s = v ?? string.Empty;
                if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                {
                    s = "\"" + s.Replace("\"", "\"\"") + "\"";
                }
                escaped.Add(s);
            }
            return escaped;
        }

        private async void btnExportPdf_Click(object sender, EventArgs e)
        {
            var opt = cmbReportType.SelectedItem as ReportOption;
            if (opt == null || _reportsService == null) return;

            try
            {
                DateTime fromUtc = dtpFrom.Value.Date.ToUniversalTime();
                DateTime toUtc = dtpTo.Value.Date.AddDays(1).AddSeconds(-1).ToUniversalTime();
                var bytes = await _reportsService.DownloadReportPdfAsync(opt.Key, fromUtc, toUtc);
                string tempPath = Path.Combine(Path.GetTempPath(), "ETLC_RMS_" + opt.Key + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
                File.WriteAllBytes(tempPath, bytes);
                Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (ApiException ex)
            {
                if (_showToast != null) _showToast(ex.Message, ToastTone.Error);
            }
        }

        private sealed class ReportOption
        {
            public string Key { get; private set; }
            public string Label { get; private set; }
            public ReportOption(string key, string label) { Key = key; Label = label; }
            public override string ToString() { return Label; }
        }
    }
}
