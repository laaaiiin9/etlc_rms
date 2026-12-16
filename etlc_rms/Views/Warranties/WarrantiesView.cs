using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.contracts.Inventory;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Warranties
{
    public sealed class WarrantiesView : UserControl, IModuleView
    {
        private CrmApiService _crmService;
        private InventoryApiService _inventoryService;
        private Action<string, ToastTone> _showToast;

        private PageHeader _pageHeader;
        private KpiCard _kpiActiveWarranties;
        private KpiCard _kpiClaimedWarranties;
        private KpiCard _kpiActiveInstallments;
        private KpiCard _kpiOverdueInstallments;

        private RmsTabControl _tabs;

        // Warranties tab
        private TextBox _txtWrnSearch;
        private ComboBox _cmbWrnStatus;
        private DataGridView _dgvWarranties;

        // Installments tab
        private TextBox _txtInsSearch;
        private ComboBox _cmbInsStatus;
        private DataGridView _dgvInstallments;

        private LoadingOverlay _loadingOverlay;

        public WarrantiesView()
        {
            BackColor = Theme.Background;
            Padding = new Padding(24);
            BuildUi();
        }

        public string PageTitle
        {
            get { return "Warranties & Installments"; }
        }

        public void Initialize(CrmApiService crmService, InventoryApiService inventoryService, Action<string, ToastTone> showToast)
        {
            _crmService = crmService;
            _inventoryService = inventoryService;
            _showToast = showToast;
        }

        private void BuildUi()
        {
            _pageHeader = new PageHeader
            {
                Dock = DockStyle.Top,
                Height = 68,
                Title = "Warranties & Installments",
                Subtitle = "Manage appliance and furniture warranty coverage, service claims, and in-house installment plans."
            };

            var kpiRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 136,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 12),
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++)
            {
                kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }

            _kpiActiveWarranties = new KpiCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Title = "Active Warranties", ValueText = "0", ChangeText = "Valid coverage", IconGlyph = "\uE730" };
            _kpiClaimedWarranties = new KpiCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Title = "Warranty Claims", ValueText = "0", ChangeText = "Units serviced", IconGlyph = "\uE90F" };
            _kpiActiveInstallments = new KpiCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Title = "Active Installments", ValueText = "0", ChangeText = "Ongoing plans", IconGlyph = "\uE8C7" };
            _kpiOverdueInstallments = new KpiCard { Dock = DockStyle.Fill, Margin = new Padding(0), Title = "Overdue Accounts", ValueText = "0", ChangeText = "Requires follow-up", IconGlyph = "\uE7BA" };

            kpiRow.Controls.Add(_kpiActiveWarranties, 0, 0);
            kpiRow.Controls.Add(_kpiClaimedWarranties, 1, 0);
            kpiRow.Controls.Add(_kpiActiveInstallments, 2, 0);
            kpiRow.Controls.Add(_kpiOverdueInstallments, 3, 0);

            _tabs = new RmsTabControl { Dock = DockStyle.Fill };
            _tabs.TabPages.Add(BuildWarrantiesTab());
            _tabs.TabPages.Add(BuildInstallmentsTab());

            _loadingOverlay = new LoadingOverlay { Dock = DockStyle.Fill, Visible = false };

            Controls.Add(_tabs);
            Controls.Add(kpiRow);
            Controls.Add(_pageHeader);
            Controls.Add(_loadingOverlay);
            _loadingOverlay.BringToFront();
        }

        private TabPage BuildWarrantiesTab()
        {
            var tab = new TabPage("Warranties") { BackColor = Theme.Background, Padding = new Padding(0, 12, 0, 0) };
            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16), CornerRadius = 8 };
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 4, 0, 8) };

            _txtWrnSearch = new TextBox { Width = 250, Location = new Point(0, 9), Font = new Font("Segoe UI", 10f) };
            _txtWrnSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await LoadWarrantiesAsync(); };

            _cmbWrnStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(258, 9), Width = 135, Font = new Font("Segoe UI", 9.5f) };
            _cmbWrnStatus.Items.AddRange(new object[] { "All Status", "Active", "Claimed", "Expired" });
            _cmbWrnStatus.SelectedIndex = 0;
            _cmbWrnStatus.SelectedIndexChanged += async (s, e) => await LoadWarrantiesAsync();

            var btnSearch = new RmsButton { Text = "Search", Variant = RmsButtonVariant.Secondary, Size = new Size(92, 34), Location = new Point(401, 6) };
            btnSearch.Click += async (s, e) => await LoadWarrantiesAsync();

            var btnRegister = new RmsButton { Text = "+ Register Warranty", Variant = RmsButtonVariant.Primary, Size = new Size(190, 34) };
            btnRegister.Click += async (s, e) => await RegisterWarrantyAsync();

            var btnClaim = new RmsButton { Text = "Mark Claimed", Variant = RmsButtonVariant.Secondary, Size = new Size(145, 34) };
            btnClaim.Click += async (s, e) => await ClaimWarrantyAsync();

            var flpActions = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            flpActions.Controls.Add(btnRegister);
            flpActions.Controls.Add(btnClaim);

            toolbar.Controls.Add(_txtWrnSearch);
            toolbar.Controls.Add(_cmbWrnStatus);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(flpActions);

            _dgvWarranties = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            UiHelpers.ConfigureGridDefaults(_dgvWarranties);
            _dgvWarranties.Columns.Add("colWrnNo", "Warranty #");
            _dgvWarranties.Columns.Add("colWrnCust", "Customer");
            _dgvWarranties.Columns.Add("colWrnProd", "Product");
            _dgvWarranties.Columns.Add("colWrnSerial", "Serial #");
            _dgvWarranties.Columns.Add("colWrnPurch", "Purchased");
            _dgvWarranties.Columns.Add("colWrnExp", "Expires");
            _dgvWarranties.Columns.Add("colWrnStatus", "Status");
            _dgvWarranties.Columns.Add("colWrnNotes", "Claim Notes");

            card.Controls.Add(_dgvWarranties);
            card.Controls.Add(toolbar);
            tab.Controls.Add(card);
            return tab;
        }

        private TabPage BuildInstallmentsTab()
        {
            var tab = new TabPage("Installments") { BackColor = Theme.Background, Padding = new Padding(0, 12, 0, 0) };
            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16), CornerRadius = 8 };
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 4, 0, 8) };

            _txtInsSearch = new TextBox { Width = 240, Location = new Point(0, 9), Font = new Font("Segoe UI", 10f) };
            _txtInsSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await LoadInstallmentsAsync(); };

            _cmbInsStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(248, 9), Width = 135, Font = new Font("Segoe UI", 9.5f) };
            _cmbInsStatus.Items.AddRange(new object[] { "All Status", "Active", "Overdue", "Completed" });
            _cmbInsStatus.SelectedIndex = 0;
            _cmbInsStatus.SelectedIndexChanged += async (s, e) => await LoadInstallmentsAsync();

            var btnSearch = new RmsButton { Text = "Search", Variant = RmsButtonVariant.Secondary, Size = new Size(90, 34), Location = new Point(391, 6) };
            btnSearch.Click += async (s, e) => await LoadInstallmentsAsync();

            var btnNew = new RmsButton { Text = "+ New Plan", Variant = RmsButtonVariant.Primary, Size = new Size(135, 34) };
            btnNew.Click += async (s, e) => await CreateInstallmentPlanAsync();

            var btnPay = new RmsButton { Text = "Record Payment", Variant = RmsButtonVariant.Secondary, Size = new Size(160, 34) };
            btnPay.Click += async (s, e) => await RecordInstallmentPaymentAsync();

            var btnHistory = new RmsButton { Text = "Payment History", Variant = RmsButtonVariant.Ghost, Size = new Size(155, 34) };
            btnHistory.Click += (s, e) => ShowInstallmentHistory();

            var flpActions = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            flpActions.Controls.Add(btnNew);
            flpActions.Controls.Add(btnPay);
            flpActions.Controls.Add(btnHistory);

            toolbar.Controls.Add(_txtInsSearch);
            toolbar.Controls.Add(_cmbInsStatus);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(flpActions);

            _dgvInstallments = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            UiHelpers.ConfigureGridDefaults(_dgvInstallments);
            _dgvInstallments.Columns.Add("colPlanNo", "Plan #");
            _dgvInstallments.Columns.Add("colPlanCust", "Customer");
            _dgvInstallments.Columns.Add("colPlanItem", "Item");
            _dgvInstallments.Columns.Add("colPlanTotal", "Total");
            _dgvInstallments.Columns.Add("colPlanDown", "Down Payment");
            _dgvInstallments.Columns.Add("colPlanMonthly", "Monthly");
            _dgvInstallments.Columns.Add("colPlanRem", "Remaining");
            _dgvInstallments.Columns.Add("colPlanDue", "Next Due");
            _dgvInstallments.Columns.Add("colPlanStatus", "Status");

            card.Controls.Add(_dgvInstallments);
            card.Controls.Add(toolbar);
            tab.Controls.Add(card);
            return tab;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _crmService == null) return;

            _loadingOverlay.ShowLoading("Loading warranties and installments...");
            try
            {
                await LoadWarrantiesAsync();
                await LoadInstallmentsAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                _loadingOverlay.HideLoading();
            }
        }

        private async Task LoadWarrantiesAsync()
        {
            string statusFilter = _cmbWrnStatus.SelectedIndex <= 0 ? null : _cmbWrnStatus.SelectedItem.ToString();
            var items = await _crmService.GetWarrantiesAsync(_txtWrnSearch.Text.Trim(), statusFilter);

            _kpiActiveWarranties.ValueText = items.Count(w => string.Equals(w.Status, "Active", StringComparison.OrdinalIgnoreCase)).ToString();
            _kpiClaimedWarranties.ValueText = items.Count(w => string.Equals(w.Status, "Claimed", StringComparison.OrdinalIgnoreCase)).ToString();

            _dgvWarranties.Rows.Clear();
            foreach (var w in items)
            {
                int idx = _dgvWarranties.Rows.Add(
                    w.WarrantyNumber,
                    w.CustomerName,
                    w.ProductName,
                    w.SerialNumber,
                    w.PurchaseDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    w.ExpiryDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    w.Status,
                    w.ClaimNotes);
                _dgvWarranties.Rows[idx].Tag = w;
                if (string.Equals(w.Status, "Expired", StringComparison.OrdinalIgnoreCase))
                    _dgvWarranties.Rows[idx].DefaultCellStyle.ForeColor = Theme.Danger;
                else if (string.Equals(w.Status, "Claimed", StringComparison.OrdinalIgnoreCase))
                    _dgvWarranties.Rows[idx].DefaultCellStyle.ForeColor = Theme.Warning;
            }
        }

        private async Task LoadInstallmentsAsync()
        {
            string statusFilter = _cmbInsStatus.SelectedIndex <= 0 ? null : _cmbInsStatus.SelectedItem.ToString();
            var items = await _crmService.GetInstallmentPlansAsync(_txtInsSearch.Text.Trim(), statusFilter);

            _kpiActiveInstallments.ValueText = items.Count(p => string.Equals(p.Status, "Active", StringComparison.OrdinalIgnoreCase)).ToString();
            _kpiOverdueInstallments.ValueText = items.Count(p => string.Equals(p.Status, "Overdue", StringComparison.OrdinalIgnoreCase)).ToString();

            _dgvInstallments.Rows.Clear();
            foreach (var p in items)
            {
                int idx = _dgvInstallments.Rows.Add(
                    p.PlanNumber,
                    p.CustomerName,
                    p.ProductDescription,
                    p.TotalAmount.ToString("N2"),
                    p.DownPayment.ToString("N2"),
                    p.MonthlyAmortization.ToString("N2"),
                    p.RemainingBalance.ToString("N2"),
                    p.NextDueDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    p.Status);
                _dgvInstallments.Rows[idx].Tag = p;
                if (string.Equals(p.Status, "Overdue", StringComparison.OrdinalIgnoreCase))
                    _dgvInstallments.Rows[idx].DefaultCellStyle.ForeColor = Theme.Danger;
            }
        }

        private async Task RegisterWarrantyAsync()
        {
            var customers = (await _crmService.GetCustomersAsync(1, 200, string.Empty, true)).Items ?? new List<CustomerDto>();
            var products = _inventoryService != null
                ? ((await _inventoryService.GetProductsAsync(1, 200)).Items ?? new List<ProductDto>())
                : new List<ProductDto>();

            if (customers.Count == 0 || products.Count == 0)
            {
                Notify("Ensure at least one active customer and product exist first.", ToastTone.Warning);
                return;
            }

            using (var dlg = new Form { Text = "Register Warranty", Size = new Size(460, 310), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Surface })
            {
                var cmbCust = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = customers, DisplayMember = "FullName", ValueMember = "Id", Location = new Point(150, 20), Width = 270 };
                var cmbProd = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = products, DisplayMember = "Name", ValueMember = "Id", Location = new Point(150, 56), Width = 270 };
                var txtSerial = new TextBox { Location = new Point(150, 92), Width = 270 };
                var numMonths = new NumericUpDown { Location = new Point(150, 128), Width = 100, Minimum = 1, Maximum = 120, Value = 12 };

                var btnSave = new RmsButton { Text = "Register", Variant = RmsButtonVariant.Primary, Size = new Size(120, 34), Location = new Point(300, 210), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(95, 34), Location = new Point(197, 210), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[]
                {
                    new Label { Text = "Customer:", Location = new Point(20, 24), AutoSize = true }, cmbCust,
                    new Label { Text = "Product:", Location = new Point(20, 60), AutoSize = true }, cmbProd,
                    new Label { Text = "Serial Number:", Location = new Point(20, 96), AutoSize = true }, txtSerial,
                    new Label { Text = "Warranty (Months):", Location = new Point(20, 132), AutoSize = true }, numMonths,
                    btnCancel, btnSave
                });
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.CreateWarrantyAsync(new CreateWarrantyRecordRequest
                        {
                            CustomerId = (int)cmbCust.SelectedValue,
                            ProductId = (int)cmbProd.SelectedValue,
                            SerialNumber = txtSerial.Text.Trim(),
                            PurchaseDateUtc = DateTime.UtcNow,
                            WarrantyMonths = (int)numMonths.Value
                        });
                        Notify("Warranty registered.", ToastTone.Success);
                        await LoadWarrantiesAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async Task ClaimWarrantyAsync()
        {
            if (_dgvWarranties.SelectedRows.Count == 0) return;
            var wrn = _dgvWarranties.SelectedRows[0].Tag as WarrantyRecordDto;
            if (wrn == null) return;

            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureTextPrompt("Warranty Claim", "Enter claim / service notes for " + wrn.WarrantyNumber + " (S/N: " + wrn.SerialNumber + "):", false, "Mark Claimed");
                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.UpdateWarrantyStatusAsync(wrn.Id, "Claimed", prompt.TextValue.Trim());
                        Notify("Warranty marked as claimed.", ToastTone.Success);
                        await LoadWarrantiesAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async Task CreateInstallmentPlanAsync()
        {
            var customers = (await _crmService.GetCustomersAsync(1, 200, string.Empty, true)).Items ?? new List<CustomerDto>();
            if (customers.Count == 0)
            {
                Notify("Register a customer first before creating an installment plan.", ToastTone.Warning);
                return;
            }

            using (var dlg = new Form { Text = "New Installment Plan", Size = new Size(460, 420), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Surface })
            {
                var cmbCust = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = customers, DisplayMember = "FullName", ValueMember = "Id", Location = new Point(150, 20), Width = 270 };
                var txtItem = new TextBox { Location = new Point(150, 56), Width = 270 };
                var numTotal = new NumericUpDown { Location = new Point(150, 92), Width = 140, Maximum = 10000000, DecimalPlaces = 2, Value = 15000 };
                var numDown = new NumericUpDown { Location = new Point(150, 128), Width = 140, Maximum = 10000000, DecimalPlaces = 2, Value = 3000 };
                var numRate = new NumericUpDown { Location = new Point(150, 164), Width = 100, Maximum = 100, DecimalPlaces = 2, Value = 10 };
                var numMonths = new NumericUpDown { Location = new Point(150, 200), Width = 100, Minimum = 1, Maximum = 60, Value = 6 };
                var txtNotes = new TextBox { Location = new Point(150, 236), Width = 270, Height = 60, Multiline = true };

                var btnSave = new RmsButton { Text = "Create Plan", Variant = RmsButtonVariant.Primary, Size = new Size(130, 34), Location = new Point(290, 320), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(95, 34), Location = new Point(187, 320), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[]
                {
                    new Label { Text = "Customer:", Location = new Point(20, 24), AutoSize = true }, cmbCust,
                    new Label { Text = "Item / Model:", Location = new Point(20, 60), AutoSize = true }, txtItem,
                    new Label { Text = "Total Price (PHP):", Location = new Point(20, 96), AutoSize = true }, numTotal,
                    new Label { Text = "Down Payment:", Location = new Point(20, 132), AutoSize = true }, numDown,
                    new Label { Text = "Interest Rate (%):", Location = new Point(20, 168), AutoSize = true }, numRate,
                    new Label { Text = "Term (Months):", Location = new Point(20, 204), AutoSize = true }, numMonths,
                    new Label { Text = "Notes:", Location = new Point(20, 240), AutoSize = true }, txtNotes,
                    btnCancel, btnSave
                });
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.CreateInstallmentPlanAsync(new CreateInstallmentPlanRequest
                        {
                            CustomerId = (int)cmbCust.SelectedValue,
                            ProductDescription = txtItem.Text.Trim(),
                            TotalAmount = numTotal.Value,
                            DownPayment = numDown.Value,
                            InterestRatePercent = numRate.Value,
                            TermMonths = (int)numMonths.Value,
                            StartDateUtc = DateTime.UtcNow,
                            Notes = txtNotes.Text.Trim()
                        });
                        Notify("Installment plan created.", ToastTone.Success);
                        await LoadInstallmentsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async Task RecordInstallmentPaymentAsync()
        {
            if (_dgvInstallments.SelectedRows.Count == 0) return;
            var plan = _dgvInstallments.SelectedRows[0].Tag as InstallmentPlanDto;
            if (plan == null) return;

            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureNumberPrompt(
                    "Record Monthly Amortization",
                    string.Format("Payment for {0} ({1}) — Remaining: {2:N2}:", plan.PlanNumber, plan.CustomerName, plan.RemainingBalance),
                    1m,
                    plan.RemainingBalance,
                    true,
                    "Monthly amortization payment",
                    "Record Payment");

                if (prompt.ShowDialog(this) == DialogResult.OK && prompt.NumericValue > 0)
                {
                    try
                    {
                        await _crmService.RecordInstallmentPaymentAsync(plan.Id, new RecordInstallmentPaymentRequest
                        {
                            AmountPaid = prompt.NumericValue,
                            PaymentMethod = "Cash",
                            Notes = prompt.SecondaryTextValue.Trim()
                        });
                        Notify("Installment payment recorded.", ToastTone.Success);
                        await LoadInstallmentsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private void ShowInstallmentHistory()
        {
            if (_dgvInstallments.SelectedRows.Count == 0) return;
            var plan = _dgvInstallments.SelectedRows[0].Tag as InstallmentPlanDto;
            if (plan == null) return;

            string msg = plan.Payments.Count == 0
                ? "No amortization payments recorded yet."
                : string.Join(Environment.NewLine, plan.Payments.Select(p =>
                    string.Format("{0} | {1:yyyy-MM-dd} | PHP {2:N2} ({3}) {4}", p.ReceiptNumber, p.PaidAtUtc.ToLocalTime(), p.AmountPaid, p.PaymentMethod, p.Notes)));

            MessageBox.Show(this, msg, "Payment History — " + plan.PlanNumber, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
