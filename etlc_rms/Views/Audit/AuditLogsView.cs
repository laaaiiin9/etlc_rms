using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Audit;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;
using Newtonsoft.Json.Linq;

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
                    int idx = dgvLogs.Rows.Add(
                        log.OccurredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                        log.Username ?? "System",
                        FormatActionName(log.Action),
                        SplitCamelCase(log.EntityName),
                        log.EntityId.HasValue ? log.EntityId.Value.ToString() : "-",
                        BuildSimpleSummary(log));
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

        private static string FormatActionName(string action)
        {
            if (string.IsNullOrWhiteSpace(action)) return "-";
            int dot = action.LastIndexOf('.');
            string verb = dot >= 0 && dot < action.Length - 1 ? action.Substring(dot + 1) : action;
            verb = verb.Replace("Archive", "Deactivate");
            return SplitCamelCase(verb);
        }

        private static string SplitCamelCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return Regex.Replace(input, "([a-z])([A-Z])", "$1 $2");
        }

        private static string BuildSimpleSummary(AuditLogDto log)
        {
            if (!string.IsNullOrWhiteSpace(log.Notes))
            {
                return log.Notes;
            }

            string actionLabel = FormatActionName(log.Action);
            string entityLabel = SplitCamelCase(log.EntityName);
            var oldProps = ParseJsonObject(log.OldValuesJson);
            var newProps = ParseJsonObject(log.NewValuesJson);

            string subject = GetDisplaySubject(newProps) ?? GetDisplaySubject(oldProps);
            string idSuffix = log.EntityId.HasValue ? " (#" + log.EntityId.Value + ")" : string.Empty;

            if (log.Action != null && log.Action.IndexOf("Archive", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return string.IsNullOrEmpty(subject)
                    ? "Deactivated " + entityLabel + idSuffix
                    : "Deactivated " + entityLabel + ": " + subject;
            }

            if (log.Action != null && log.Action.IndexOf("Restore", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return string.IsNullOrEmpty(subject)
                    ? "Restored " + entityLabel + idSuffix
                    : "Restored " + entityLabel + ": " + subject;
            }

            if (oldProps.Count > 0 && newProps.Count > 0)
            {
                var changes = new List<string>();
                foreach (var kv in newProps)
                {
                    if (kv.Key == "IsDeleted") continue;
                    string oldVal;
                    if (oldProps.TryGetValue(kv.Key, out oldVal) && oldVal != kv.Value)
                    {
                        changes.Add(SplitCamelCase(kv.Key) + ": " + oldVal + " -> " + kv.Value);
                    }
                    else if (!oldProps.ContainsKey(kv.Key))
                    {
                        changes.Add(SplitCamelCase(kv.Key) + ": " + kv.Value);
                    }
                }
                if (changes.Count > 0)
                {
                    return string.Join(", ", changes);
                }
            }

            if (newProps.Count > 0)
            {
                var parts = new List<string>();
                foreach (var kv in newProps)
                {
                    if (kv.Key == "IsDeleted") continue;
                    parts.Add(SplitCamelCase(kv.Key) + ": " + kv.Value);
                }
                if (parts.Count > 0)
                {
                    return string.Join(", ", parts);
                }
            }

            return actionLabel + " " + entityLabel + idSuffix;
        }

        private static string GetDisplaySubject(Dictionary<string, string> props)
        {
            string val;
            if (props.TryGetValue("Name", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (props.TryGetValue("FullName", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (props.TryGetValue("Username", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (props.TryGetValue("OrderNumber", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (props.TryGetValue("ReceiptNumber", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (props.TryGetValue("CustomerNumber", out val) && !string.IsNullOrWhiteSpace(val)) return val;
            return null;
        }

        private static Dictionary<string, string> ParseJsonObject(string json)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(json)) return result;

            try
            {
                var token = JToken.Parse(json);
                var obj = token as JObject;
                if (obj != null)
                {
                    foreach (var prop in obj.Properties())
                    {
                        string val = prop.Value == null || prop.Value.Type == JTokenType.Null
                            ? "-"
                            : prop.Value.ToString();
                        if (prop.Name == "IsActive")
                        {
                            val = string.Equals(val, "True", StringComparison.OrdinalIgnoreCase) ? "Active" : "Inactive";
                        }
                        result[prop.Name] = val;
                    }
                }
            }
            catch
            {
                // Ignore non-JSON payloads
            }

            return result;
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
                new KeyValuePair<string, string>("Date & Time", log.OccurredAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")),
                new KeyValuePair<string, string>("Performed By", log.Username ?? "System"),
                new KeyValuePair<string, string>("Action", FormatActionName(log.Action)),
                new KeyValuePair<string, string>("Record Type", SplitCamelCase(log.EntityName)),
                new KeyValuePair<string, string>("Record ID", log.EntityId.HasValue ? log.EntityId.Value.ToString() : "-"),
                new KeyValuePair<string, string>("Summary", BuildSimpleSummary(log))
            };

            var sb = new StringBuilder();
            var oldProps = ParseJsonObject(log.OldValuesJson);
            var newProps = ParseJsonObject(log.NewValuesJson);

            if (oldProps.Count > 0)
            {
                sb.AppendLine("Before:");
                foreach (var kv in oldProps)
                {
                    if (kv.Key == "IsDeleted") continue;
                    sb.AppendLine("  • " + SplitCamelCase(kv.Key) + ": " + kv.Value);
                }
                sb.AppendLine();
            }

            if (newProps.Count > 0)
            {
                sb.AppendLine("After:");
                foreach (var kv in newProps)
                {
                    if (kv.Key == "IsDeleted") continue;
                    sb.AppendLine("  • " + SplitCamelCase(kv.Key) + ": " + kv.Value);
                }
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(FormatActionName(log.Action), "Audit Log Entry #" + log.Id, fields, sb.ToString().TrimEnd());
                dlg.ShowDialog(this);
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
