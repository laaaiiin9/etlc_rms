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

namespace etlc_rms.Views.Crm
{
    public partial class CrmView
    {
        private InventoryApiService _inventoryService;
        private bool _extendedTabsInitialized;

        // Installments tab controls
        private DataGridView _dgvInstallments;
        private TextBox _txtInstallmentSearch;

        // Warranties tab controls
        private DataGridView _dgvWarranties;
        private TextBox _txtWarrantySearch;

        // Tickets tab controls
        private DataGridView _dgvTickets;
        private TextBox _txtTicketSearch;

        public void SetInventoryService(InventoryApiService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        private void EnsureExtendedTabsInitialized()
        {
            if (_extendedTabsInitialized || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            _extendedTabsInitialized = true;

            EnhanceCustomersInlineToggle();
            EnhancePromotionsCrud();
            BuildTicketsTab();
        }

        private void EnhanceCustomersInlineToggle()
        {
            if (dgvCustomers == null || dgvCustomers.Columns.Contains("colCustToggle")) return;

            var colToggle = new DataGridViewButtonColumn
            {
                Name = "colCustToggle",
                HeaderText = "Action",
                FlatStyle = FlatStyle.Flat,
                Width = 105,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            dgvCustomers.Columns.Add(colToggle);

            dgvCustomers.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvCustomers.Columns[e.ColumnIndex].Name != "colCustToggle") return;
                var cust = dgvCustomers.Rows[e.RowIndex].Tag as CustomerDto;
                if (cust == null) return;
                bool isActive = cust.IsActive && !cust.IsDeleted;
                e.Value = isActive ? "Deactivate" : "Activate";
                e.CellStyle.BackColor = isActive ? Theme.Danger : Theme.Success;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = isActive ? Theme.Danger : Theme.Success;
                e.CellStyle.SelectionForeColor = Color.White;
                e.FormattingApplied = true;
            };

            dgvCustomers.CellClick += async (s, e) =>
            {
                if (e.RowIndex < 0 || dgvCustomers.Columns[e.ColumnIndex].Name != "colCustToggle") return;
                var cust = dgvCustomers.Rows[e.RowIndex].Tag as CustomerDto;
                if (cust == null) return;
                bool isActive = cust.IsActive && !cust.IsDeleted;
                try
                {
                    if (isActive)
                    {
                        if (!UiHelpers.ConfirmDestructiveAction(this, "deactivate", cust.FullName)) return;
                        await _crmService.ArchiveCustomerAsync(cust.Id);
                        Notify("Customer deactivated.", ToastTone.Success);
                    }
                    else
                    {
                        await _crmService.RestoreCustomerAsync(cust.Id);
                        Notify("Customer activated.", ToastTone.Success);
                    }
                    await LoadCustomersAsync();
                }
                catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
            };
        }

        private void EnhancePromotionsCrud()
        {
            if (pnlPromoToolbar == null) return;

            var btnAddPromo = new RmsButton
            {
                Text = "+ New Promotion",
                Variant = RmsButtonVariant.Primary,
                Size = new Size(165, 34),
                Dock = DockStyle.Right
            };
            btnAddPromo.Click += async (s, e) => await CreatePromotionAsync();
            pnlPromoToolbar.Controls.Add(btnAddPromo);
        }

        private async Task CreatePromotionAsync()
        {
            using (var dlg = new Form
            {
                Text = "New Promotion",
                Size = new Size(460, 380),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Theme.Surface
            })
            {
                var txtCode = new TextBox { Location = new Point(150, 20), Width = 270 };
                var txtName = new TextBox { Location = new Point(150, 56), Width = 270 };
                var cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(150, 92), Width = 160 };
                cmbType.Items.AddRange(new object[] { "Percentage", "FixedAmount" });
                cmbType.SelectedIndex = 0;
                var numValue = new NumericUpDown { Location = new Point(150, 128), Width = 140, Maximum = 1000000, DecimalPlaces = 2, Value = 10 };
                var numMin = new NumericUpDown { Location = new Point(150, 164), Width = 140, Maximum = 10000000, DecimalPlaces = 2, Value = 1000 };
                var dtpStart = new DateTimePicker { Location = new Point(150, 200), Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
                var dtpEnd = new DateTimePicker { Location = new Point(150, 236), Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(30) };

                var btnSave = new RmsButton { Text = "Save Promotion", Variant = RmsButtonVariant.Primary, Size = new Size(145, 34), Location = new Point(275, 290), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(95, 34), Location = new Point(172, 290), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[]
                {
                    new Label { Text = "Promo Code:", Location = new Point(20, 24), AutoSize = true }, txtCode,
                    new Label { Text = "Name:", Location = new Point(20, 60), AutoSize = true }, txtName,
                    new Label { Text = "Discount Type:", Location = new Point(20, 96), AutoSize = true }, cmbType,
                    new Label { Text = "Discount Value:", Location = new Point(20, 132), AutoSize = true }, numValue,
                    new Label { Text = "Min. Purchase:", Location = new Point(20, 168), AutoSize = true }, numMin,
                    new Label { Text = "Start Date:", Location = new Point(20, 204), AutoSize = true }, dtpStart,
                    new Label { Text = "End Date:", Location = new Point(20, 240), AutoSize = true }, dtpEnd,
                    btnCancel, btnSave
                });
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.CreatePromotionAsync(new SavePromotionRequest
                        {
                            Code = txtCode.Text.Trim(),
                            Name = txtName.Text.Trim(),
                            DiscountType = cmbType.SelectedItem.ToString(),
                            DiscountValue = numValue.Value,
                            MinimumPurchaseAmount = numMin.Value,
                            StartDateUtc = DateTime.SpecifyKind(dtpStart.Value.Date, DateTimeKind.Utc),
                            EndDateUtc = DateTime.SpecifyKind(dtpEnd.Value.Date.AddDays(1).AddSeconds(-1), DateTimeKind.Utc),
                            IsActive = true
                        });
                        Notify("Promotion created.", ToastTone.Success);
                        await LoadPromotionsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private void BuildInstallmentsTab()
        {
            var tab = new TabPage("Installments");
            tab.BackColor = Theme.Background;
            tab.Padding = new Padding(0, 12, 0, 0);

            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 44 };

            _txtInstallmentSearch = new TextBox { Width = 240, Location = new Point(0, 8), Font = new Font("Segoe UI", 10f) };
            _txtInstallmentSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await LoadInstallmentsAsync(); };

            var btnSearch = new RmsButton { Text = "Search", Variant = RmsButtonVariant.Secondary, Size = new Size(80, 32), Location = new Point(248, 5) };
            btnSearch.Click += async (s, e) => await LoadInstallmentsAsync();

            var btnNew = new RmsButton { Text = "+ New Plan", Variant = RmsButtonVariant.Primary, Size = new Size(130, 34) };
            btnNew.Click += async (s, e) => await CreateInstallmentPlanAsync();

            var btnPay = new RmsButton { Text = "Record Payment", Variant = RmsButtonVariant.Secondary, Size = new Size(160, 34) };
            btnPay.Click += async (s, e) => await RecordInstallmentPaymentAsync();

            var btnHistory = new RmsButton { Text = "Payment History", Variant = RmsButtonVariant.Ghost, Size = new Size(155, 34) };
            btnHistory.Click += (s, e) => ShowInstallmentHistory();

            var flpRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            flpRight.Controls.Add(btnNew);
            flpRight.Controls.Add(btnPay);
            flpRight.Controls.Add(btnHistory);

            toolbar.Controls.Add(_txtInstallmentSearch);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(flpRight);

            _dgvInstallments = CreateStandardGrid();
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
            tabCrm.TabPages.Add(tab);
        }

        private void BuildWarrantiesTab()
        {
            var tab = new TabPage("Warranties");
            tab.BackColor = Theme.Background;
            tab.Padding = new Padding(0, 12, 0, 0);

            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 44 };

            _txtWarrantySearch = new TextBox { Width = 240, Location = new Point(0, 8), Font = new Font("Segoe UI", 10f) };
            _txtWarrantySearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await LoadWarrantiesAsync(); };

            var btnSearch = new RmsButton { Text = "Search", Variant = RmsButtonVariant.Secondary, Size = new Size(80, 32), Location = new Point(248, 5) };
            btnSearch.Click += async (s, e) => await LoadWarrantiesAsync();

            var btnNew = new RmsButton { Text = "+ Register Warranty", Variant = RmsButtonVariant.Primary, Size = new Size(150, 32) };
            btnNew.Click += async (s, e) => await CreateWarrantyAsync();

            var btnClaim = new RmsButton { Text = "Mark Claimed", Variant = RmsButtonVariant.Secondary, Size = new Size(120, 32) };
            btnClaim.Click += async (s, e) => await ClaimWarrantyAsync();

            var flpRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            flpRight.Controls.Add(btnNew);
            flpRight.Controls.Add(btnClaim);

            toolbar.Controls.Add(_txtWarrantySearch);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(flpRight);

            _dgvWarranties = CreateStandardGrid();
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
            tabCrm.TabPages.Add(tab);
        }

        private void BuildTicketsTab()
        {
            var tab = new TabPage("Interaction");
            tab.BackColor = Theme.Background;
            tab.Padding = new Padding(0, 12, 0, 0);

            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 48 };

            _txtTicketSearch = new TextBox { Width = 250, Location = new Point(0, 9), Font = new Font("Segoe UI", 10f) };
            _txtTicketSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await LoadTicketsAsync(); };

            var btnSearch = new RmsButton { Text = "Search", Variant = RmsButtonVariant.Secondary, Size = new Size(90, 34), Location = new Point(258, 6) };
            btnSearch.Click += async (s, e) => await LoadTicketsAsync();

            var btnView = new RmsButton { Text = "View Details", Variant = RmsButtonVariant.Ghost, Size = new Size(125, 34) };
            btnView.Click += (s, e) => ShowSelectedTicketDetails();

            var btnNew = new RmsButton { Text = "+ Log Interaction", Variant = RmsButtonVariant.Primary, Size = new Size(165, 34) };
            btnNew.Click += async (s, e) => await CreateTicketAsync();

            var btnResolve = new RmsButton { Text = "Mark Resolved", Variant = RmsButtonVariant.Secondary, Size = new Size(150, 34) };
            btnResolve.Click += async (s, e) => await ResolveTicketAsync();

            var flpRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            flpRight.Controls.Add(btnNew);
            flpRight.Controls.Add(btnResolve);
            flpRight.Controls.Add(btnView);

            toolbar.Controls.Add(_txtTicketSearch);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(flpRight);

            _dgvTickets = CreateStandardGrid();
            _dgvTickets.Columns.Add("colTktNo", "Ref #");
            _dgvTickets.Columns.Add("colTktCust", "Customer");
            _dgvTickets.Columns.Add("colTktType", "Type");
            _dgvTickets.Columns.Add("colTktSubj", "Subject");
            _dgvTickets.Columns.Add("colTktStatus", "Status");
            _dgvTickets.Columns.Add("colTktRes", "Resolution");
            _dgvTickets.Columns.Add("colTktDate", "Logged Date");
            _dgvTickets.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowSelectedTicketDetails(); };

            card.Controls.Add(_dgvTickets);
            card.Controls.Add(toolbar);
            tab.Controls.Add(card);
            tabCrm.TabPages.Add(tab);
        }

        private void ShowSelectedTicketDetails()
        {
            if (_dgvTickets == null || _dgvTickets.SelectedRows.Count == 0) return;
            var tkt = _dgvTickets.SelectedRows[0].Tag as CustomerTicketDto;
            if (tkt == null) return;

            using (var dlg = new Form
            {
                Text = "Interaction Details — " + tkt.TicketNumber,
                Size = new Size(560, 460),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Theme.Surface
            })
            {
                var lblHeader = new Label
                {
                    Text = string.Format("{0}  •  {1}  •  {2}", tkt.TicketNumber, tkt.Type, tkt.Status),
                    Font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold),
                    ForeColor = Theme.Primary,
                    Location = new Point(24, 20),
                    AutoSize = true
                };

                var lblMeta = new Label
                {
                    Text = string.Format("Customer: {0}   |   Logged: {1:yyyy-MM-dd HH:mm}", tkt.CustomerName, tkt.CreatedAtUtc.ToLocalTime()),
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Theme.TextMuted,
                    Location = new Point(24, 48),
                    AutoSize = true
                };

                var lblSubjTitle = new Label { Text = "Subject", Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), ForeColor = Theme.Text, Location = new Point(24, 82), AutoSize = true };
                var txtSubj = new TextBox { Text = tkt.Subject, ReadOnly = true, BackColor = Theme.Background, BorderStyle = BorderStyle.FixedSingle, Location = new Point(24, 104), Width = 496, Font = new Font("Segoe UI", 10f) };

                var lblDescTitle = new Label { Text = "Full Description", Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), ForeColor = Theme.Text, Location = new Point(24, 140), AutoSize = true };
                var txtDesc = new TextBox { Text = tkt.Description, ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, BackColor = Theme.Background, BorderStyle = BorderStyle.FixedSingle, Location = new Point(24, 162), Size = new Size(496, 105), Font = new Font("Segoe UI", 10f) };

                var lblResTitle = new Label { Text = "Resolution Notes", Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold), ForeColor = Theme.Text, Location = new Point(24, 278), AutoSize = true };
                var txtRes = new TextBox { Text = string.IsNullOrWhiteSpace(tkt.ResolutionNotes) ? "(Pending resolution)" : tkt.ResolutionNotes, ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, BackColor = Theme.Background, BorderStyle = BorderStyle.FixedSingle, Location = new Point(24, 300), Size = new Size(496, 64), Font = new Font("Segoe UI", 10f) };

                var btnClose = new RmsButton { Text = "Close", Variant = RmsButtonVariant.Primary, Size = new Size(100, 34), Location = new Point(420, 376), DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { lblHeader, lblMeta, lblSubjTitle, txtSubj, lblDescTitle, txtDesc, lblResTitle, txtRes, btnClose });
                dlg.AcceptButton = btnClose;
                dlg.ShowDialog(this);
            }
        }

        private static DataGridView CreateStandardGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Theme.Surface,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 38 },
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Theme.Border
            };
            UiHelpers.ConfigureGridDefaults(grid);
            return grid;
        }

        private async Task LoadExtendedTabsAsync()
        {
            EnsureExtendedTabsInitialized();
            await LoadTicketsAsync();
        }

        private async Task LoadInstallmentsAsync()
        {
            if (_crmService == null || _dgvInstallments == null) return;
            var items = await _crmService.GetInstallmentPlansAsync(_txtInstallmentSearch.Text.Trim());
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
                {
                    _dgvInstallments.Rows[idx].DefaultCellStyle.ForeColor = Theme.Danger;
                }
            }
        }

        private async Task LoadWarrantiesAsync()
        {
            if (_crmService == null || _dgvWarranties == null) return;
            var items = await _crmService.GetWarrantiesAsync(_txtWarrantySearch.Text.Trim());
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
            }
        }

        private async Task LoadTicketsAsync()
        {
            if (_crmService == null || _dgvTickets == null) return;
            var items = await _crmService.GetTicketsAsync(_txtTicketSearch.Text.Trim());
            _dgvTickets.Rows.Clear();
            foreach (var t in items)
            {
                int idx = _dgvTickets.Rows.Add(
                    t.TicketNumber,
                    t.CustomerName,
                    t.Type,
                    t.Subject,
                    t.Status,
                    t.ResolutionNotes,
                    t.CreatedAtUtc.ToLocalTime().ToString("yyyy-MM-dd"));
                _dgvTickets.Rows[idx].Tag = t;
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

                var btnSave = new RmsButton { Text = "Create Plan", Variant = RmsButtonVariant.Primary, Size = new Size(120, 34), Location = new Point(300, 320), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(90, 34), Location = new Point(200, 320), DialogResult = DialogResult.Cancel };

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

            decimal suggested = Math.Min(plan.MonthlyAmortization, plan.RemainingBalance);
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

        private async Task CreateWarrantyAsync()
        {
            var customers = (await _crmService.GetCustomersAsync(1, 200, string.Empty, true)).Items ?? new List<CustomerDto>();
            var products = _inventoryService != null
                ? ((await _inventoryService.GetProductsAsync(1, 200)).Items ?? new List<ProductDto>())
                : new List<ProductDto>();

            if (customers.Count == 0 || products.Count == 0)
            {
                Notify("Ensure at least one active customer and product exist before registering a warranty.", ToastTone.Warning);
                return;
            }

            using (var dlg = new Form { Text = "Register Warranty", Size = new Size(460, 310), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Surface })
            {
                var cmbCust = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = customers, DisplayMember = "FullName", ValueMember = "Id", Location = new Point(150, 20), Width = 270 };
                var cmbProd = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = products, DisplayMember = "Name", ValueMember = "Id", Location = new Point(150, 56), Width = 270 };
                var txtSerial = new TextBox { Location = new Point(150, 92), Width = 270 };
                var numMonths = new NumericUpDown { Location = new Point(150, 128), Width = 100, Minimum = 1, Maximum = 120, Value = 12 };

                var btnSave = new RmsButton { Text = "Register", Variant = RmsButtonVariant.Primary, Size = new Size(110, 34), Location = new Point(310, 210), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(90, 34), Location = new Point(210, 210), DialogResult = DialogResult.Cancel };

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

        private async Task CreateTicketAsync()
        {
            var customers = (await _crmService.GetCustomersAsync(1, 200, string.Empty, true)).Items ?? new List<CustomerDto>();
            if (customers.Count == 0)
            {
                Notify("Register a customer first before creating a ticket.", ToastTone.Warning);
                return;
            }

            using (var dlg = new Form { Text = "New Customer Ticket", Size = new Size(460, 350), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Theme.Surface })
            {
                var cmbCust = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = customers, DisplayMember = "FullName", ValueMember = "Id", Location = new Point(130, 20), Width = 290 };
                var cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(130, 56), Width = 160 };
                cmbType.Items.AddRange(new object[] { "Inquiry", "Complaint", "Feedback" });
                cmbType.SelectedIndex = 0;
                var txtSubj = new TextBox { Location = new Point(130, 92), Width = 290 };
                var txtDesc = new TextBox { Location = new Point(130, 128), Width = 290, Height = 90, Multiline = true };

                var btnSave = new RmsButton { Text = "Save Ticket", Variant = RmsButtonVariant.Primary, Size = new Size(110, 34), Location = new Point(310, 250), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(90, 34), Location = new Point(210, 250), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[]
                {
                    new Label { Text = "Customer:", Location = new Point(20, 24), AutoSize = true }, cmbCust,
                    new Label { Text = "Type:", Location = new Point(20, 60), AutoSize = true }, cmbType,
                    new Label { Text = "Subject:", Location = new Point(20, 96), AutoSize = true }, txtSubj,
                    new Label { Text = "Description:", Location = new Point(20, 132), AutoSize = true }, txtDesc,
                    btnCancel, btnSave
                });
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.CreateTicketAsync(new CreateCustomerTicketRequest
                        {
                            CustomerId = (int)cmbCust.SelectedValue,
                            Type = cmbType.SelectedItem.ToString(),
                            Subject = txtSubj.Text.Trim(),
                            Description = txtDesc.Text.Trim()
                        });
                        Notify("Customer ticket recorded.", ToastTone.Success);
                        await LoadTicketsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async Task ResolveTicketAsync()
        {
            if (_dgvTickets.SelectedRows.Count == 0) return;
            var tkt = _dgvTickets.SelectedRows[0].Tag as CustomerTicketDto;
            if (tkt == null) return;

            using (var dlg = new Form
            {
                Text = "Resolve Interaction — " + tkt.TicketNumber,
                Size = new Size(520, 340),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Theme.Surface
            })
            {
                var lblTitle = new Label
                {
                    Text = tkt.Subject,
                    Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold),
                    ForeColor = Theme.Primary,
                    Location = new Point(24, 20),
                    Size = new Size(456, 24),
                    AutoEllipsis = true
                };
                var lblCustomer = new Label
                {
                    Text = string.Format("Customer: {0}  •  Type: {1}", tkt.CustomerName, tkt.Type),
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Theme.TextMuted,
                    Location = new Point(24, 46),
                    AutoSize = true
                };
                var lblNotes = new Label
                {
                    Text = "Resolution Notes",
                    Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                    ForeColor = Theme.Text,
                    Location = new Point(24, 80),
                    AutoSize = true
                };
                var txtNotes = new TextBox
                {
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new Point(24, 104),
                    Size = new Size(456, 125),
                    Font = new Font("Segoe UI", 10f),
                    Text = string.IsNullOrWhiteSpace(tkt.ResolutionNotes) ? string.Empty : tkt.ResolutionNotes
                };

                var btnConfirm = new RmsButton { Text = "Mark Resolved", Variant = RmsButtonVariant.Primary, Size = new Size(145, 36), Location = new Point(335, 246), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(95, 36), Location = new Point(232, 246), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[] { lblTitle, lblCustomer, lblNotes, txtNotes, btnCancel, btnConfirm });
                dlg.AcceptButton = btnConfirm;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _crmService.UpdateTicketStatusAsync(tkt.Id, "Resolved", txtNotes.Text.Trim());
                        Notify("Interaction marked as resolved.", ToastTone.Success);
                        await LoadTicketsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }
    }
}
