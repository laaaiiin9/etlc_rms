using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Purchasing
{
    public partial class PurchasingView : UserControl, IModuleView
    {
        private PurchasingApiService _purchasingService;
        private SuppliersApiService _suppliersService;
        private InventoryApiService _inventoryService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        public PurchasingView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvOrders);
            UiHelpers.ConfigureGridDefaults(dgvReceipts);
            UiHelpers.ConfigureGridDefaults(dgvSuppliers);
            cmbPoStatusFilter.SelectedIndex = 0;
            cmbSupStatusFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "Purchasing"; }
        }

        public void Initialize(
            PurchasingApiService purchasingService,
            SuppliersApiService suppliersService,
            InventoryApiService inventoryService,
            Session session,
            Action<string, ToastTone> showToast)
        {
            _purchasingService = purchasingService;
            _suppliersService = suppliersService;
            _inventoryService = inventoryService;
            _session = session;
            _showToast = showToast;
            ApplyPermissions();
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _purchasingService == null) return;

            loadingOverlay.ShowLoading("Loading purchasing data...");
            try
            {
                await LoadOrdersAsync();
                await LoadReceiptsAsync();
                await LoadSuppliersAsync();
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
            bool canCreatePo = _session != null && _session.HasPermission(Permissions.PurchaseOrders.Create);
            bool canApprovePo = _session != null && _session.HasPermission(Permissions.PurchaseOrders.Approve);
            bool canReceive = _session != null && _session.HasPermission(Permissions.GoodsReceipts.Receive);
            bool canManageSuppliers = _session != null && _session.HasPermission(Permissions.Suppliers.Manage);

            btnNewPo.Visible = canCreatePo;
            btnSubmitPo.Visible = canCreatePo;
            btnApprovePo.Visible = canApprovePo;
            btnRejectPo.Visible = canApprovePo;
            btnMarkSent.Visible = _session != null && _session.HasPermission(Permissions.PurchaseOrders.Manage);
            btnReceiveGoods.Visible = canReceive;
            btnAddSupplier.Visible = canManageSuppliers;
            btnEditSupplier.Visible = canManageSuppliers;
            btnArchiveSupplier.Visible = false;
            btnRestoreSupplier.Visible = false;

            if (canManageSuppliers)
            {
                UiHelpers.AttachInlineStatusToggle<SupplierDto>(
                    dgvSuppliers,
                    "colSupToggle",
                    sup => sup.IsActive && !sup.IsDeleted,
                    sup => sup.Name,
                    async sup =>
                    {
                        try
                        {
                            await _suppliersService.ArchiveSupplierAsync(sup.Id);
                            Notify("Supplier deactivated.", ToastTone.Success);
                            await LoadSuppliersAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    },
                    async sup =>
                    {
                        try
                        {
                            await _suppliersService.RestoreSupplierAsync(sup.Id);
                            Notify("Supplier activated.", ToastTone.Success);
                            await LoadSuppliersAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    });
            }
        }

        private async Task LoadOrdersAsync()
        {
            string statusFilter = cmbPoStatusFilter.SelectedIndex > 0 ? cmbPoStatusFilter.SelectedItem.ToString() : null;
            var result = await _purchasingService.GetOrdersAsync(1, 100, statusFilter);
            string term = searchOrders.SearchText.Trim();
            dgvOrders.Rows.Clear();
            foreach (var po in result.Items)
            {
                if (!string.IsNullOrEmpty(term) &&
                    po.OrderNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0 &&
                    (po.SupplierName == null || po.SupplierName.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0))
                {
                    continue;
                }
                int idx = dgvOrders.Rows.Add(
                    po.OrderNumber,
                    po.SupplierName,
                    po.OrderDateUtc.ToLocalTime().ToString("yyyy-MM-dd"),
                    po.Lines.Count.ToString(),
                    po.TotalAmount.ToString("N2"),
                    po.Status);
                dgvOrders.Rows[idx].Tag = po;
            }
            UpdateOrderButtons();
        }

        private async Task LoadReceiptsAsync()
        {
            var result = await _purchasingService.GetReceiptsAsync(1, 100);
            string term = searchReceipts.SearchText.Trim();
            dgvReceipts.Rows.Clear();
            foreach (var gr in result.Items)
            {
                if (!string.IsNullOrEmpty(term) &&
                    gr.ReceiptNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0 &&
                    (gr.OrderNumber == null || gr.OrderNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0) &&
                    (gr.SupplierName == null || gr.SupplierName.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0) &&
                    (gr.DeliveryNoteNumber == null || gr.DeliveryNoteNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0))
                {
                    continue;
                }
                int idx = dgvReceipts.Rows.Add(
                    gr.ReceiptNumber,
                    gr.OrderNumber,
                    gr.SupplierName,
                    gr.ReceivedDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    gr.DeliveryNoteNumber ?? "-",
                    gr.Lines.Count.ToString());
                dgvReceipts.Rows[idx].Tag = gr;
            }
        }

        private async Task LoadSuppliersAsync()
        {
            bool activeOnly = cmbSupStatusFilter.SelectedIndex == 0;
            bool includeArchived = cmbSupStatusFilter.SelectedIndex != 0;
            var result = await _suppliersService.GetSuppliersAsync(1, 100, searchSuppliers.SearchText.Trim(), activeOnly, includeArchived);
            var items = result.Items ?? new List<SupplierDto>();
            if (cmbSupStatusFilter.SelectedIndex == 1)
            {
                items = items.Where(s => s.IsDeleted || !s.IsActive).ToList();
            }

            dgvSuppliers.Rows.Clear();
            foreach (var s in items)
            {
                bool inactive = s.IsDeleted || !s.IsActive;
                int idx = dgvSuppliers.Rows.Add(
                    s.Id.ToString(),
                    s.Name,
                    s.ContactPerson ?? string.Empty,
                    s.Phone ?? string.Empty,
                    s.PaymentTermsDays + " days",
                    inactive ? "Inactive" : "Active");
                dgvSuppliers.Rows[idx].Tag = s;
                if (inactive)
                {
                    dgvSuppliers.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }
            UpdateSupplierButtons();
        }

        private void UpdateSupplierButtons()
        {
            var sup = dgvSuppliers.SelectedRows.Count > 0 ? dgvSuppliers.SelectedRows[0].Tag as SupplierDto : null;
            bool has = sup != null;
            bool inactive = has && (sup.IsDeleted || !sup.IsActive);
            btnEditSupplier.Enabled = has && !inactive;
            btnArchiveSupplier.Enabled = has && !inactive;
            btnRestoreSupplier.Enabled = has && inactive;
        }

        private PurchaseOrderDto SelectedOrder()
        {
            return dgvOrders.SelectedRows.Count > 0 ? dgvOrders.SelectedRows[0].Tag as PurchaseOrderDto : null;
        }

        private void UpdateOrderButtons()
        {
            var po = SelectedOrder();
            bool has = po != null;
            btnSubmitPo.Enabled = has && (po.Status == "Draft" || po.Status == "Rejected");
            btnApprovePo.Enabled = has && po.Status == "Submitted";
            btnRejectPo.Enabled = has && po.Status == "Submitted";
            btnMarkSent.Enabled = has && po.Status == "Approved";
            btnDownloadPdf.Enabled = has && (po.Status == "Approved" || po.Status == "Sent" || po.Status == "PartiallyReceived" || po.Status == "Received" || po.Status == "Closed");
            btnReceiveGoods.Enabled = has && (po.Status == "Approved" || po.Status == "Sent" || po.Status == "PartiallyReceived");
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e) { UpdateOrderButtons(); }
        private void dgvSuppliers_SelectionChanged(object sender, EventArgs e) { UpdateSupplierButtons(); }

        private async void searchOrders_SearchChanged(object sender, string text)
        {
            if (_purchasingService == null) return;
            try { await LoadOrdersAsync(); } catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbPoStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_purchasingService == null) return;
            try { await LoadOrdersAsync(); } catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchReceipts_SearchChanged(object sender, string text)
        {
            if (_purchasingService == null) return;
            try { await LoadReceiptsAsync(); } catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchSuppliers_SearchChanged(object sender, string text)
        {
            if (_suppliersService == null) return;
            try { await LoadSuppliersAsync(); } catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbSupStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppliersService == null) return;
            try { await LoadSuppliersAsync(); } catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            var sup = dgvSuppliers.SelectedRows[0].Tag as SupplierDto;
            if (sup == null) return;

            loadingOverlay.ShowLoading("Restoring supplier...");
            try
            {
                await _suppliersService.RestoreSupplierAsync(sup.Id);
                Notify("Supplier restored.", ToastTone.Success);
                await LoadSuppliersAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
            finally { loadingOverlay.HideLoading(); }
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var po = SelectedOrder();
            if (po == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("PO ID", po.Id.ToString()),
                new KeyValuePair<string, string>("PO #", po.OrderNumber),
                new KeyValuePair<string, string>("Supplier", po.SupplierName),
                new KeyValuePair<string, string>("Status", po.Status),
                new KeyValuePair<string, string>("Order Date", po.OrderDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
                new KeyValuePair<string, string>("Expected Delivery", po.ExpectedDeliveryDateUtc.HasValue ? po.ExpectedDeliveryDateUtc.Value.ToLocalTime().ToString("yyyy-MM-dd") : "-"),
                new KeyValuePair<string, string>("Subtotal", po.Subtotal.ToString("N2")),
                new KeyValuePair<string, string>("Tax", po.TaxAmount.ToString("N2")),
                new KeyValuePair<string, string>("Total Amount", po.TotalAmount.ToString("N2")),
                new KeyValuePair<string, string>("Notes", po.Notes ?? "-")
            };

            string extra = null;
            if (po.Lines != null && po.Lines.Count > 0)
            {
                var lines = new List<string> { "Line Items:" };
                foreach (var line in po.Lines)
                {
                    lines.Add(string.Format("  {0} ({1}) | Ordered: {2:N0} | Received: {3:N0} | Unit Cost: {4:N2} | Total: {5:N2}",
                        line.ProductName, line.ProductCode, line.OrderedQuantity, line.ReceivedQuantity, line.UnitCost, line.LineTotal));
                }
                extra = string.Join(Environment.NewLine, lines);
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(po.OrderNumber, "Purchase Order — " + po.SupplierName, fields, extra);
                dlg.ShowDialog(this);
            }
        }

        private void dgvReceipts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvReceipts.SelectedRows.Count == 0) return;
            var gr = dgvReceipts.SelectedRows[0].Tag as GoodsReceiptDto;
            if (gr == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Receipt ID", gr.Id.ToString()),
                new KeyValuePair<string, string>("Receipt #", gr.ReceiptNumber),
                new KeyValuePair<string, string>("PO #", gr.OrderNumber),
                new KeyValuePair<string, string>("Supplier", gr.SupplierName),
                new KeyValuePair<string, string>("Received Date", gr.ReceivedDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
                new KeyValuePair<string, string>("Delivery Note", gr.DeliveryNoteNumber ?? "-"),
                new KeyValuePair<string, string>("Notes", gr.Notes ?? "-")
            };

            string extra = null;
            if (gr.Lines != null && gr.Lines.Count > 0)
            {
                var lines = new List<string> { "Received Items:" };
                foreach (var line in gr.Lines)
                {
                    lines.Add(string.Format("  {0} | Accepted: {1:N0} | Damaged: {2:N0} | Missing: {3:N0} | Unit Cost: {4:N2}",
                        line.ProductName, line.AcceptedQuantity, line.DamagedQuantity, line.MissingQuantity, line.UnitCost));
                }
                extra = string.Join(Environment.NewLine, lines);
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(gr.ReceiptNumber, "Goods Receipt — " + gr.OrderNumber, fields, extra);
                dlg.ShowDialog(this);
            }
        }

        private void dgvSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSuppliers.SelectedRows.Count == 0) return;
            var s = dgvSuppliers.SelectedRows[0].Tag as SupplierDto;
            if (s == null) return;

            bool inactive = s.IsDeleted || !s.IsActive;
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Supplier ID", s.Id.ToString()),
                new KeyValuePair<string, string>("Name", s.Name),
                new KeyValuePair<string, string>("Contact Person", s.ContactPerson ?? "-"),
                new KeyValuePair<string, string>("Phone", s.Phone ?? "-"),
                new KeyValuePair<string, string>("Email", s.Email ?? "-"),
                new KeyValuePair<string, string>("Address", s.Address ?? "-"),
                new KeyValuePair<string, string>("Tax ID", s.TaxId ?? "-"),
                new KeyValuePair<string, string>("Payment Terms", s.PaymentTermsDays + " days"),
                new KeyValuePair<string, string>("Status", inactive ? "Inactive" : "Active")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(s.Name, "Supplier #" + s.Id, fields);
                dlg.ShowDialog(this);
            }
        }

        private async void btnArchiveSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            var sup = dgvSuppliers.SelectedRows[0].Tag as SupplierDto;
            if (sup == null) return;

            if (!UiHelpers.ConfirmDestructiveAction(this, "deactivate", sup.Name)) return;

            loadingOverlay.ShowLoading("Deactivating supplier...");
            try
            {
                await _suppliersService.ArchiveSupplierAsync(sup.Id);
                Notify("Supplier deactivated.", ToastTone.Success);
                await LoadSuppliersAsync();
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

        private async void btnNewPo_Click(object sender, EventArgs e)
        {
            var suppliers = await _suppliersService.GetSuppliersAsync(1, 200, null, true);
            var products = await _inventoryService.GetProductsAsync(1, 200, null, null, null, true);
            using (var dlg = new PurchaseOrderEditorDialog())
            {
                dlg.Initialize(_purchasingService, suppliers.Items, products.Items);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Purchase order created in Draft.", ToastTone.Success);
                    await LoadOrdersAsync();
                }
            }
        }

        private async void btnSubmitPo_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            try
            {
                await _purchasingService.SubmitOrderAsync(po.Id);
                Notify(po.OrderNumber + " submitted for approval.", ToastTone.Success);
                await LoadOrdersAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnApprovePo_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            try
            {
                await _purchasingService.ApproveOrderAsync(po.Id);
                Notify(po.OrderNumber + " approved. PDF is now enabled.", ToastTone.Success);
                await LoadOrdersAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRejectPo_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            if (!UiHelpers.ConfirmDestructiveAction(this, "reject", po.OrderNumber)) return;
            try
            {
                await _purchasingService.RejectOrderAsync(po.Id, "Rejected by Manager.");
                Notify(po.OrderNumber + " rejected.", ToastTone.Info);
                await LoadOrdersAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnMarkSent_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            try
            {
                await _purchasingService.MarkSentAsync(po.Id);
                Notify(po.OrderNumber + " marked as Sent.", ToastTone.Success);
                await LoadOrdersAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnDownloadPdf_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            try
            {
                var bytes = await _purchasingService.DownloadOrderPdfAsync(po.Id);
                string tempPath = Path.Combine(Path.GetTempPath(), po.OrderNumber + ".pdf");
                File.WriteAllBytes(tempPath, bytes);
                Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnReceiveGoods_Click(object sender, EventArgs e)
        {
            var po = SelectedOrder();
            if (po == null) return;
            bool canOverReceive = _session != null && _session.HasPermission(Permissions.GoodsReceipts.ApproveOverReceive);
            using (var dlg = new GoodsReceiptDialog())
            {
                dlg.Initialize(_purchasingService, po, canOverReceive);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Goods receipt posted. Accepted stock updated.", ToastTone.Success);
                    await LoadOrdersAsync();
                    await LoadReceiptsAsync();
                }
            }
        }

        private async void btnAddSupplier_Click(object sender, EventArgs e)
        {
            using (var dlg = new SupplierEditorDialog())
            {
                dlg.Initialize(_suppliersService);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Supplier created.", ToastTone.Success);
                    await LoadSuppliersAsync();
                }
            }
        }

        private async void btnEditSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            var sup = dgvSuppliers.SelectedRows[0].Tag as SupplierDto;
            if (sup == null) return;

            using (var dlg = new SupplierEditorDialog())
            {
                dlg.Initialize(_suppliersService, sup);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Supplier updated.", ToastTone.Success);
                    await LoadSuppliersAsync();
                }
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
