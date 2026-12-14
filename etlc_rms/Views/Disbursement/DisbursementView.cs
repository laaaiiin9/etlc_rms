using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Disbursement;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Disbursement
{
    public partial class DisbursementView : UserControl, IModuleView
    {
        private DisbursementApiService _disbursementService;
        private PurchasingApiService _purchasingService;
        private SuppliersApiService _suppliersService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        public DisbursementView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvInvoices);
            UiHelpers.ConfigureGridDefaults(dgvPayments);
            UiHelpers.ConfigureGridDefaults(dgvExpenses);
            cmbInvStatusFilter.SelectedIndex = 0;
            cmbPayStatusFilter.SelectedIndex = 0;
            cmbExpStatusFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "Disbursement"; }
        }

        public void Initialize(
            DisbursementApiService disbursementService,
            PurchasingApiService purchasingService,
            SuppliersApiService suppliersService,
            Session session,
            Action<string, ToastTone> showToast)
        {
            _disbursementService = disbursementService;
            _purchasingService = purchasingService;
            _suppliersService = suppliersService;
            _session = session;
            _showToast = showToast;
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            bool canManageInvoices = _session != null && _session.HasPermission(Permissions.Invoices.Manage);
            bool canManagePayments = _session != null && _session.HasPermission(Permissions.Disbursements.Manage);
            bool canManageExpenses = _session != null && _session.HasPermission(Permissions.Expenses.Manage);

            btnNewInvoice.Visible = canManageInvoices;
            btnPayInvoice.Visible = canManagePayments;
            btnReversePayment.Visible = canManagePayments;
            btnNewExpense.Visible = canManageExpenses;
            btnReverseExpense.Visible = canManageExpenses;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _disbursementService == null) return;

            loadingOverlay.ShowLoading("Loading disbursement data...");
            try
            {
                if (_session == null || _session.HasPermission(Permissions.Invoices.View))
                {
                    await LoadInvoicesAsync();
                }
                if (_session == null || _session.HasPermission(Permissions.Disbursements.View))
                {
                    await LoadPaymentsAsync();
                }
                if (_session == null || _session.HasPermission(Permissions.Expenses.View))
                {
                    await LoadExpensesAsync();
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

        private async Task LoadInvoicesAsync()
        {
            string status = null;
            bool? discrepancyOnly = null;
            if (cmbInvStatusFilter.SelectedIndex == 1) status = "Unpaid";
            else if (cmbInvStatusFilter.SelectedIndex == 2) status = "PartiallyPaid";
            else if (cmbInvStatusFilter.SelectedIndex == 3) status = "Paid";
            else if (cmbInvStatusFilter.SelectedIndex == 4) discrepancyOnly = true;

            var result = await _disbursementService.GetInvoicesAsync(1, 100, searchInvoices.SearchText.Trim(), status, discrepancyOnly);
            dgvInvoices.Rows.Clear();
            foreach (var inv in result.Items)
            {
                string link = string.IsNullOrEmpty(inv.ReceiptNumber)
                    ? (inv.OrderNumber ?? "-")
                    : (inv.OrderNumber + " / " + inv.ReceiptNumber);
                int idx = dgvInvoices.Rows.Add(
                    inv.InvoiceNumber,
                    inv.SupplierName,
                    link,
                    inv.DueDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    inv.AcceptedPayableAmount.ToString("N2"),
                    inv.PaidAmount.ToString("N2"),
                    inv.BalanceAmount.ToString("N2"),
                    inv.HasMatchDiscrepancy ? "Discrepancy" : "Matched",
                    inv.Status);
                dgvInvoices.Rows[idx].Tag = inv;

                if (inv.HasMatchDiscrepancy)
                {
                    dgvInvoices.Rows[idx].Cells[7].Style.ForeColor = Theme.Danger;
                    dgvInvoices.Rows[idx].Cells[7].Style.Font = new Font(dgvInvoices.Font, FontStyle.Bold);
                }
                else
                {
                    dgvInvoices.Rows[idx].Cells[7].Style.ForeColor = Theme.Success;
                }
            }
            UpdateInvoiceButtons();
        }

        private async Task LoadPaymentsAsync()
        {
            string status = cmbPayStatusFilter.SelectedIndex > 0 ? cmbPayStatusFilter.SelectedItem.ToString() : null;
            var result = await _disbursementService.GetPaymentsAsync(1, 100, searchPayments.SearchText.Trim(), status);
            dgvPayments.Rows.Clear();
            foreach (var p in result.Items)
            {
                int idx = dgvPayments.Rows.Add(
                    p.DisbursementNumber,
                    p.PaymentDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    p.InvoiceNumber,
                    p.SupplierName,
                    p.PaymentMethod,
                    p.Amount.ToString("N2"),
                    p.Status);
                dgvPayments.Rows[idx].Tag = p;
                if (p.Status == "Reversed")
                {
                    dgvPayments.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }
            UpdatePaymentButtons();
        }

        private async Task LoadExpensesAsync()
        {
            string status = cmbExpStatusFilter.SelectedIndex > 0 ? cmbExpStatusFilter.SelectedItem.ToString() : null;
            var result = await _disbursementService.GetExpensesAsync(1, 100, searchExpenses.SearchText.Trim(), null, status);
            dgvExpenses.Rows.Clear();
            foreach (var e in result.Items)
            {
                int idx = dgvExpenses.Rows.Add(
                    e.ExpenseNumber,
                    e.ExpenseDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    e.ExpenseCategoryName,
                    e.Payee ?? "-",
                    e.Description,
                    e.Amount.ToString("N2"),
                    string.IsNullOrEmpty(e.AttachmentFileName) ? "-" : e.AttachmentFileName,
                    e.Status);
                dgvExpenses.Rows[idx].Tag = e;
                if (e.Status == "Reversed")
                {
                    dgvExpenses.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }
            UpdateExpenseButtons();
        }

        private void UpdateInvoiceButtons()
        {
            var inv = dgvInvoices.SelectedRows.Count > 0 ? dgvInvoices.SelectedRows[0].Tag as SupplierInvoiceDto : null;
            btnPayInvoice.Enabled = inv != null && inv.BalanceAmount > 0m;
        }

        private void UpdatePaymentButtons()
        {
            var pay = dgvPayments.SelectedRows.Count > 0 ? dgvPayments.SelectedRows[0].Tag as DisbursementDto : null;
            btnReversePayment.Enabled = pay != null && pay.Status == "Posted";
        }

        private void UpdateExpenseButtons()
        {
            var exp = dgvExpenses.SelectedRows.Count > 0 ? dgvExpenses.SelectedRows[0].Tag as ExpenseDto : null;
            btnReverseExpense.Enabled = exp != null && exp.Status == "Posted";
            btnViewAttachment.Enabled = exp != null && exp.AttachmentId.HasValue;
        }

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e) { UpdateInvoiceButtons(); }
        private void dgvPayments_SelectionChanged(object sender, EventArgs e) { UpdatePaymentButtons(); }
        private void dgvExpenses_SelectionChanged(object sender, EventArgs e) { UpdateExpenseButtons(); }

        private async void searchInvoices_SearchChanged(object sender, string text) { if (_disbursementService != null) await LoadInvoicesAsync(); }
        private async void cmbInvStatusFilter_SelectedIndexChanged(object sender, EventArgs e) { if (_disbursementService != null) await LoadInvoicesAsync(); }
        private async void searchPayments_SearchChanged(object sender, string text) { if (_disbursementService != null) await LoadPaymentsAsync(); }
        private async void cmbPayStatusFilter_SelectedIndexChanged(object sender, EventArgs e) { if (_disbursementService != null) await LoadPaymentsAsync(); }
        private async void searchExpenses_SearchChanged(object sender, string text) { if (_disbursementService != null) await LoadExpensesAsync(); }
        private async void cmbExpStatusFilter_SelectedIndexChanged(object sender, EventArgs e) { if (_disbursementService != null) await LoadExpensesAsync(); }

        private async void btnNewInvoice_Click(object sender, EventArgs e)
        {
            var suppliers = await _suppliersService.GetSuppliersAsync(1, 200, null, true);
            var orders = await _purchasingService.GetOrdersAsync(1, 200);
            var receipts = await _purchasingService.GetReceiptsAsync(1, 200);

            using (var dlg = new SupplierInvoiceDialog())
            {
                dlg.Initialize(_disbursementService, suppliers.Items, orders.Items, receipts.Items);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string msg = dlg.CreatedInvoice != null && dlg.CreatedInvoice.HasMatchDiscrepancy
                        ? "Invoice recorded with a 3-way match discrepancy flag."
                        : "Supplier invoice recorded.";
                    Notify(msg, dlg.CreatedInvoice != null && dlg.CreatedInvoice.HasMatchDiscrepancy ? ToastTone.Warning : ToastTone.Success);
                    await LoadInvoicesAsync();
                }
            }
        }

        private async void btnPayInvoice_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0) return;
            var inv = dgvInvoices.SelectedRows[0].Tag as SupplierInvoiceDto;
            if (inv == null || inv.BalanceAmount <= 0m) return;

            using (var dlg = new DisbursementPaymentDialog())
            {
                dlg.Initialize(_disbursementService, inv);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Payment posted and invoice balance updated.", ToastTone.Success);
                    await LoadInvoicesAsync();
                    await LoadPaymentsAsync();
                }
            }
        }

        private async void btnReversePayment_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0) return;
            var pay = dgvPayments.SelectedRows[0].Tag as DisbursementDto;
            if (pay == null || pay.Status != "Posted") return;

            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureTextPrompt("Reverse Payment", "Enter reason for reversing " + pay.DisbursementNumber + ":", false, "Reverse");
                if (prompt.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(prompt.TextValue))
                {
                    try
                    {
                        await _disbursementService.ReversePaymentAsync(pay.Id, prompt.TextValue.Trim());
                        Notify("Payment reversed and invoice balance restored.", ToastTone.Info);
                        await LoadInvoicesAsync();
                        await LoadPaymentsAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async void btnNewExpense_Click(object sender, EventArgs e)
        {
            var categories = await _disbursementService.GetExpenseCategoriesAsync();
            using (var dlg = new ExpenseEditorDialog())
            {
                dlg.Initialize(_disbursementService, categories);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Expense recorded.", ToastTone.Success);
                    await LoadExpensesAsync();
                }
            }
        }

        private async void btnReverseExpense_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0) return;
            var exp = dgvExpenses.SelectedRows[0].Tag as ExpenseDto;
            if (exp == null || exp.Status != "Posted") return;

            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureTextPrompt("Reverse Expense", "Enter reason for reversing " + exp.ExpenseNumber + ":", false, "Reverse");
                if (prompt.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(prompt.TextValue))
                {
                    try
                    {
                        await _disbursementService.ReverseExpenseAsync(exp.Id, prompt.TextValue.Trim());
                        Notify("Expense reversed.", ToastTone.Info);
                        await LoadExpensesAsync();
                    }
                    catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                }
            }
        }

        private async void btnViewAttachment_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0) return;
            var exp = dgvExpenses.SelectedRows[0].Tag as ExpenseDto;
            if (exp == null || !exp.AttachmentId.HasValue) return;

            try
            {
                var bytes = await _disbursementService.DownloadAttachmentAsync(exp.AttachmentId.Value);
                string fileName = string.IsNullOrWhiteSpace(exp.AttachmentFileName) ? ("attachment_" + exp.AttachmentId.Value + ".bin") : exp.AttachmentFileName;
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);
                File.WriteAllBytes(tempPath, bytes);
                Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var inv = dgvInvoices.Rows[e.RowIndex].Tag as SupplierInvoiceDto;
            if (inv == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Invoice #", inv.InvoiceNumber),
                new KeyValuePair<string, string>("Supplier", inv.SupplierName),
                new KeyValuePair<string, string>("Purchase Order", inv.OrderNumber ?? "-"),
                new KeyValuePair<string, string>("Goods Receipt", inv.ReceiptNumber ?? "-"),
                new KeyValuePair<string, string>("Invoice Date", inv.InvoiceDateUtc.ToLocalTime().ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("Due Date", inv.DueDateUtc.ToLocalTime().ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("Invoiced Amount", "₱" + inv.InvoicedAmount.ToString("N2")),
                new KeyValuePair<string, string>("Accepted Payable", "₱" + inv.AcceptedPayableAmount.ToString("N2")),
                new KeyValuePair<string, string>("Paid Amount", "₱" + inv.PaidAmount.ToString("N2")),
                new KeyValuePair<string, string>("Remaining Balance", "₱" + inv.BalanceAmount.ToString("N2")),
                new KeyValuePair<string, string>("3-Way Match", inv.HasMatchDiscrepancy ? "Discrepancy Flagged" : "Matched"),
                new KeyValuePair<string, string>("Status", inv.Status)
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(inv.InvoiceNumber, "Supplier Invoice — " + inv.SupplierName, fields, inv.DiscrepancyNotes);
                dlg.ShowDialog(this);
            }
        }

        private void dgvPayments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var pay = dgvPayments.Rows[e.RowIndex].Tag as DisbursementDto;
            if (pay == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Voucher #", pay.DisbursementNumber),
                new KeyValuePair<string, string>("Invoice #", pay.InvoiceNumber),
                new KeyValuePair<string, string>("Supplier", pay.SupplierName),
                new KeyValuePair<string, string>("Payment Date", pay.PaymentDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
                new KeyValuePair<string, string>("Amount", "₱" + pay.Amount.ToString("N2")),
                new KeyValuePair<string, string>("Method", pay.PaymentMethod),
                new KeyValuePair<string, string>("Reference #", pay.ReferenceNumber ?? "-"),
                new KeyValuePair<string, string>("Status", pay.Status),
                new KeyValuePair<string, string>("Notes", pay.Notes ?? "-"),
                new KeyValuePair<string, string>("Reversal Reason", pay.ReversalReason ?? "-")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(pay.DisbursementNumber, "Supplier Payment", fields);
                dlg.ShowDialog(this);
            }
        }

        private void dgvExpenses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var exp = dgvExpenses.Rows[e.RowIndex].Tag as ExpenseDto;
            if (exp == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Expense #", exp.ExpenseNumber),
                new KeyValuePair<string, string>("Category", exp.ExpenseCategoryName),
                new KeyValuePair<string, string>("Date", exp.ExpenseDateUtc.ToLocalTime().ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("Amount", "₱" + exp.Amount.ToString("N2")),
                new KeyValuePair<string, string>("Method", exp.PaymentMethod),
                new KeyValuePair<string, string>("Payee", exp.Payee ?? "-"),
                new KeyValuePair<string, string>("Reference #", exp.ReferenceNumber ?? "-"),
                new KeyValuePair<string, string>("Receipt File", exp.AttachmentFileName ?? "None"),
                new KeyValuePair<string, string>("Status", exp.Status),
                new KeyValuePair<string, string>("Description", exp.Description),
                new KeyValuePair<string, string>("Reversal Reason", exp.ReversalReason ?? "-")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(exp.ExpenseNumber, "Operational Expense", fields);
                dlg.ShowDialog(this);
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
