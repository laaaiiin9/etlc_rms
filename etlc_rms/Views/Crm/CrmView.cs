using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Crm
{
    public partial class CrmView : UserControl, IModuleView
    {
        private CrmApiService _crmService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        private int _page = 1;
        private int _pageSize = 25;
        private string _search = string.Empty;

        public CrmView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvCustomers);
            UiHelpers.ConfigureGridDefaults(dgvPromotions);
            cmbCustStatusFilter.SelectedIndex = 0;
            cmbPromoStatusFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "CRM"; }
        }

        public void Initialize(CrmApiService crmService, Session session, Action<string, ToastTone> showToast)
        {
            _crmService = crmService;
            _session = session;
            _showToast = showToast;
            ApplyPermissions();
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _crmService == null) return;

            loadingOverlay.ShowLoading("Loading CRM data...");
            try
            {
                await LoadCustomersAsync();
                if (_session != null && _session.HasPermission(Permissions.Promotions.View))
                {
                    await LoadPromotionsAsync();
                }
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

        private void ApplyPermissions()
        {
            btnAddCustomer.Visible = _session != null && _session.HasPermission(Permissions.Customers.Create);
            btnEditCustomer.Visible = _session != null && _session.HasPermission(Permissions.Customers.Manage);
            btnArchiveCustomer.Visible = _session != null && _session.HasPermission(Permissions.Customers.Manage);
            btnRestoreCustomer.Visible = _session != null && _session.HasPermission(Permissions.Customers.Manage);
            btnAdjustPoints.Visible = _session != null && _session.HasPermission(Permissions.Loyalty.Adjust);
        }

        private async Task LoadCustomersAsync()
        {
            bool activeOnly = cmbCustStatusFilter.SelectedIndex == 1;
            var result = await _crmService.GetCustomersAsync(_page, _pageSize, _search, activeOnly, chkShowArchivedCustomers.Checked);
            var items = result.Items ?? new List<CustomerDto>();
            if (cmbCustStatusFilter.SelectedIndex == 2)
            {
                items = items.Where(c => !c.IsActive && !c.IsDeleted).ToList();
            }

            dgvCustomers.Rows.Clear();
            foreach (var c in items)
            {
                string lastVisit = c.LastVisitUtc.HasValue ? c.LastVisitUtc.Value.ToLocalTime().ToString("yyyy-MM-dd") : "Never";
                string statusText = c.IsDeleted ? "Archived" : (c.IsActive ? "Active" : "Inactive");
                int idx = dgvCustomers.Rows.Add(
                    c.CustomerNumber,
                    c.FullName,
                    c.Phone ?? string.Empty,
                    c.PointsBalance.ToString("N2"),
                    c.TotalSpent.ToString("N2"),
                    c.VisitCount.ToString(),
                    lastVisit,
                    statusText);
                dgvCustomers.Rows[idx].Tag = c;
                if (c.IsDeleted)
                {
                    dgvCustomers.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }
            paginationCustomers.SetPagination(result.Page, result.PageSize, result.TotalCount);
            emptyCustomers.Visible = items.Count == 0;
            dgvCustomers.Visible = items.Count > 0;
            UpdateCustomerButtons();
        }

        private async Task LoadPromotionsAsync()
        {
            var promos = await _crmService.GetPromotionsAsync();
            string term = searchPromotions.SearchText.Trim();
            dgvPromotions.Rows.Clear();
            foreach (var p in promos)
            {
                if (cmbPromoStatusFilter.SelectedIndex == 1 && !p.IsActive) continue;
                if (cmbPromoStatusFilter.SelectedIndex == 2 && p.IsActive) continue;
                if (!string.IsNullOrEmpty(term) &&
                    p.Code.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0 &&
                    p.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                int idx = dgvPromotions.Rows.Add(
                    p.Code,
                    p.Name,
                    p.DiscountType,
                    p.DiscountValue.ToString("N2"),
                    p.MinimumPurchaseAmount.HasValue ? p.MinimumPurchaseAmount.Value.ToString("N2") : "-",
                    p.StartDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    p.EndDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    p.IsActive ? "Active" : "Inactive");
                dgvPromotions.Rows[idx].Tag = p;
            }
        }

        private void UpdateCustomerButtons()
        {
            var selected = dgvCustomers.SelectedRows.Count > 0 ? dgvCustomers.SelectedRows[0].Tag as CustomerDto : null;
            bool hasSelection = selected != null;
            bool isArchived = hasSelection && selected.IsDeleted;
            btnEditCustomer.Enabled = hasSelection && !isArchived;
            btnArchiveCustomer.Enabled = hasSelection && !isArchived;
            btnRestoreCustomer.Enabled = isArchived;
            btnAdjustPoints.Enabled = hasSelection && !isArchived;
        }

        private async void searchCustomers_SearchChanged(object sender, string text)
        {
            _search = text;
            _page = 1;
            try { await LoadCustomersAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbCustStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_crmService == null) return;
            _page = 1;
            try { await LoadCustomersAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void chkShowArchivedCustomers_CheckedChanged(object sender, EventArgs e)
        {
            if (_crmService == null) return;
            _page = 1;
            try { await LoadCustomersAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchPromotions_SearchChanged(object sender, string text)
        {
            if (_crmService == null) return;
            try { await LoadPromotionsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbPromoStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_crmService == null) return;
            try { await LoadPromotionsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var cust = dgvCustomers.SelectedRows[0].Tag as CustomerDto;
            if (cust == null || !cust.IsDeleted) return;

            loadingOverlay.ShowLoading("Restoring customer...");
            try
            {
                await _crmService.RestoreCustomerAsync(cust.Id);
                Notify("Customer restored.", ToastTone.Success);
                await LoadCustomersAsync();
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

        private async void paginationCustomers_PageChanged(object sender, PageChangedEventArgs e)
        {
            _page = e.Page;
            _pageSize = e.PageSize;
            try { await LoadCustomersAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateCustomerButtons();
        }

        private async void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCustomers.SelectedRows.Count == 0) return;
            var cust = dgvCustomers.SelectedRows[0].Tag as CustomerDto;
            if (cust == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Customer ID", cust.Id.ToString()),
                new KeyValuePair<string, string>("Customer #", cust.CustomerNumber),
                new KeyValuePair<string, string>("Full Name", cust.FullName),
                new KeyValuePair<string, string>("Phone", cust.Phone ?? "-"),
                new KeyValuePair<string, string>("Email", cust.Email ?? "-"),
                new KeyValuePair<string, string>("Address", cust.Address ?? "-"),
                new KeyValuePair<string, string>("Points Balance", cust.PointsBalance.ToString("N2")),
                new KeyValuePair<string, string>("Total Spent", cust.TotalSpent.ToString("N2")),
                new KeyValuePair<string, string>("Visit Count", cust.VisitCount.ToString()),
                new KeyValuePair<string, string>("Last Visit", cust.LastVisitUtc.HasValue ? cust.LastVisitUtc.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : "Never"),
                new KeyValuePair<string, string>("Status", cust.IsDeleted ? "Archived" : (cust.IsActive ? "Active" : "Inactive"))
            };

            string extra = null;
            try
            {
                var profile = await _crmService.GetCustomerProfileAsync(cust.Id);
                if (profile != null)
                {
                    var lines = new List<string>();
                    if (profile.Purchases != null && profile.Purchases.Count > 0)
                    {
                        lines.Add("Recent Purchases:");
                        foreach (var sale in profile.Purchases)
                        {
                            lines.Add(string.Format("  {0} | {1} | Total: {2:N2} | {3}",
                                sale.SaleDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                                sale.ReceiptNumber,
                                sale.TotalAmount,
                                sale.Status));
                        }
                    }
                    if (profile.LoyaltyHistory != null && profile.LoyaltyHistory.Count > 0)
                    {
                        if (lines.Count > 0) lines.Add(string.Empty);
                        lines.Add("Recent Loyalty Transactions:");
                        foreach (var tx in profile.LoyaltyHistory)
                        {
                            lines.Add(string.Format("  {0} | {1} | {2:+0.00;-0.00;0.00} pts | Bal: {3:N2} | {4}",
                                tx.CreatedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                                tx.TransactionType,
                                tx.PointsDelta,
                                tx.BalanceAfter,
                                tx.Reason ?? string.Empty));
                        }
                    }
                    if (lines.Count > 0)
                    {
                        extra = string.Join(Environment.NewLine, lines);
                    }
                }
            }
            catch (ApiException)
            {
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(cust.FullName, "Customer Profile — " + cust.CustomerNumber, fields, extra);
                dlg.ShowDialog(this);
            }
        }

        private void dgvPromotions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPromotions.SelectedRows.Count == 0) return;
            var p = dgvPromotions.SelectedRows[0].Tag as PromotionDto;
            if (p == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Promotion ID", p.Id.ToString()),
                new KeyValuePair<string, string>("Code", p.Code),
                new KeyValuePair<string, string>("Name", p.Name),
                new KeyValuePair<string, string>("Discount Type", p.DiscountType),
                new KeyValuePair<string, string>("Discount Value", p.DiscountValue.ToString("N2")),
                new KeyValuePair<string, string>("Minimum Purchase", p.MinimumPurchaseAmount.HasValue ? p.MinimumPurchaseAmount.Value.ToString("N2") : "-"),
                new KeyValuePair<string, string>("Start Date", p.StartDateUtc.ToLocalTime().ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("End Date", p.EndDateUtc.ToLocalTime().ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("Status", p.IsActive ? "Active" : "Inactive")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(p.Name, "Promotion — " + p.Code, fields);
                dlg.ShowDialog(this);
            }
        }

        private async void btnArchiveCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var cust = dgvCustomers.SelectedRows[0].Tag as CustomerDto;
            if (cust == null) return;

            if (!UiHelpers.ConfirmDestructiveAction(this, "archive", cust.FullName)) return;

            loadingOverlay.ShowLoading("Archiving customer...");
            try
            {
                await _crmService.ArchiveCustomerAsync(cust.Id);
                Notify("Customer archived.", ToastTone.Success);
                await LoadCustomersAsync();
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

        private async void btnAddCustomer_Click(object sender, EventArgs e)
        {
            using (var dlg = new CustomerEditorDialog())
            {
                dlg.Initialize(_crmService);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Customer registered.", ToastTone.Success);
                    await LoadCustomersAsync();
                }
            }
        }

        private async void btnEditCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var cust = dgvCustomers.SelectedRows[0].Tag as CustomerDto;
            if (cust == null) return;

            using (var dlg = new CustomerEditorDialog())
            {
                dlg.Initialize(_crmService, cust);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Customer updated.", ToastTone.Success);
                    await LoadCustomersAsync();
                }
            }
        }

        private async void btnAdjustPoints_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var cust = dgvCustomers.SelectedRows[0].Tag as CustomerDto;
            if (cust == null) return;

            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureNumberPrompt(
                    "Adjust Loyalty Points",
                    "Points delta (+ to add, - to deduct) for " + cust.FullName + " (current: " + cust.PointsBalance.ToString("N2") + "):",
                    -100000m,
                    100000m,
                    true,
                    "Manual adjustment",
                    "Apply");

                if (prompt.ShowDialog(this) == DialogResult.OK && prompt.NumericValue != 0)
                {
                    try
                    {
                        await _crmService.AdjustLoyaltyAsync(cust.Id, prompt.NumericValue, prompt.SecondaryTextValue.Trim());
                        Notify("Loyalty points updated.", ToastTone.Success);
                        await LoadCustomersAsync();
                    }
                    catch (ApiException ex)
                    {
                        Notify(ex.Message, ToastTone.Error);
                    }
                }
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
