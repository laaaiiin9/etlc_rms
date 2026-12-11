using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Audit;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Audit
{
    public partial class AuditLogsView : UserControl, IModuleView
    {
        private AuditApiService _auditService;
        private Action<string, ToastTone> _showToast;

        private int _page = 1;
        private int _pageSize = 50;
        private string _search = string.Empty;

        public AuditLogsView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvLogs);
            cmbEntityFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "Audit Logs"; }
        }

        public void Initialize(AuditApiService auditService, Action<string, ToastTone> showToast)
        {
            _auditService = auditService;
            _showToast = showToast;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _auditService == null) return;

            loadingOverlay.ShowLoading("Loading audit logs...");
            try
            {
                string entityFilter = cmbEntityFilter.SelectedIndex > 0 ? cmbEntityFilter.SelectedItem.ToString() : null;
                var result = await _auditService.GetLogsAsync(_page, _pageSize, _search, entityFilter);

                dgvLogs.Rows.Clear();
                foreach (var log in result.Items)
                {
                    string summary = !string.IsNullOrWhiteSpace(log.Notes)
                        ? log.Notes
                        : (!string.IsNullOrWhiteSpace(log.NewValuesJson) ? log.NewValuesJson : log.OldValuesJson ?? string.Empty);

                    int idx = dgvLogs.Rows.Add(
                        log.OccurredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                        log.Username ?? "System",
                        log.Action,
                        log.EntityName,
                        log.EntityId.HasValue ? log.EntityId.Value.ToString() : "-",
                        summary);
                    dgvLogs.Rows[idx].Tag = log;
                }

                paginationBar.SetPagination(result.Page, result.PageSize, result.TotalCount);
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void searchLogs_SearchChanged(object sender, string text)
        {
            _search = text;
            _page = 1;
            await LoadDataAsync();
        }

        private async void cmbEntityFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _auditService == null) return;
            _page = 1;
            await LoadDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async void paginationBar_PageChanged(object sender, PageChangedEventArgs e)
        {
            _page = e.Page;
            _pageSize = e.PageSize;
            await LoadDataAsync();
        }

        private void dgvLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var log = dgvLogs.Rows[e.RowIndex].Tag as AuditLogDto;
            if (log == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Log ID", log.Id.ToString()),
                new KeyValuePair<string, string>("Timestamp", log.OccurredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")),
                new KeyValuePair<string, string>("User", log.Username ?? "System"),
                new KeyValuePair<string, string>("Action", log.Action),
                new KeyValuePair<string, string>("Entity", log.EntityName),
                new KeyValuePair<string, string>("Entity ID", log.EntityId.HasValue ? log.EntityId.Value.ToString() : "-"),
                new KeyValuePair<string, string>("Notes", string.IsNullOrWhiteSpace(log.Notes) ? "-" : log.Notes)
            };

            var sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(log.OldValuesJson))
            {
                sb.AppendLine("Previous Values:");
                sb.AppendLine(log.OldValuesJson);
                sb.AppendLine();
            }
            if (!string.IsNullOrWhiteSpace(log.NewValuesJson))
            {
                sb.AppendLine("New Values:");
                sb.AppendLine(log.NewValuesJson);
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(log.Action, "Audit Log Entry #" + log.Id, fields, sb.ToString());
                dlg.ShowDialog(this);
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
