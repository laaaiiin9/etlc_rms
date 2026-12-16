using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Inventory
{
    public partial class InventoryView : UserControl, IModuleView
    {
        private InventoryApiService _inventoryService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        private List<StockAdjustmentDto> _adjustments = new List<StockAdjustmentDto>();
        private int _movPage = 1;
        private int _movPageSize = 25;
        private string _movSearch = string.Empty;

        public InventoryView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvStockLevels);
            UiHelpers.ConfigureGridDefaults(dgvMovements);
            UiHelpers.ConfigureGridDefaults(dgvAdjustments);
            cmbStockFilter.SelectedIndex = 0;
            cmbMovementTypeFilter.SelectedIndex = 0;
            cmbAdjStatusFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "Inventory"; }
        }

        public void Initialize(InventoryApiService inventoryService, Session session, Action<string, ToastTone> showToast)
        {
            _inventoryService = inventoryService;
            _session = session;
            _showToast = showToast;
            ApplyPermissions();
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _inventoryService == null)
            {
                return;
            }

            loadingOverlay.ShowLoading("Loading inventory...");
            try
            {
                await LoadStockLevelsAsync();
                await LoadMovementsAsync();
                if (_session != null && _session.HasPermission(Permissions.StockAdjustments.View))
                {
                    await LoadAdjustmentsAsync();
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
            bool canCreateAdjust = _session != null && _session.HasPermission(Permissions.StockAdjustments.Create);
            bool canApproveAdjust = _session != null && _session.HasPermission(Permissions.StockAdjustments.Approve);

            btnNewAdjustment.Visible = canCreateAdjust;
            btnApproveAdjustment.Visible = canApproveAdjust;
            btnRejectAdjustment.Visible = canApproveAdjust;
        }

        private async Task LoadStockLevelsAsync()
        {
            string filter = null;
            if (cmbStockFilter.SelectedIndex == 1) filter = "LowStock";
            else if (cmbStockFilter.SelectedIndex == 2) filter = "OutOfStock";
            else if (cmbStockFilter.SelectedIndex == 3) filter = "InStock";

            var result = await _inventoryService.GetProductsAsync(1, 200, searchStock.SearchText, null, filter, true);
            dgvStockLevels.Rows.Clear();
            foreach (var p in result.Items)
            {
                int idx = dgvStockLevels.Rows.Add(
                    p.ProductCode,
                    p.Name,
                    p.CategoryName,
                    p.QuantityOnHand.ToString("N0"),
                    p.ReorderLevel.ToString("N0"),
                    p.UnitOfMeasure,
                    p.StockStatus);

                dgvStockLevels.Rows[idx].Tag = p;

                var statusCell = dgvStockLevels.Rows[idx].Cells[6];
                if (p.StockStatus == "Out of Stock")
                {
                    statusCell.Style.ForeColor = Theme.Danger;
                    statusCell.Style.Font = new Font(dgvStockLevels.Font, FontStyle.Bold);
                }
                else if (p.StockStatus == "Low Stock")
                {
                    statusCell.Style.ForeColor = Theme.Warning;
                    statusCell.Style.Font = new Font(dgvStockLevels.Font, FontStyle.Bold);
                }
                else
                {
                    statusCell.Style.ForeColor = Theme.Success;
                }
            }
        }

        private async Task LoadMovementsAsync()
        {
            var result = await _inventoryService.GetMovementsAsync(_movPage, _movPageSize, _movSearch);
            string typeFilter = cmbMovementTypeFilter.SelectedIndex > 0 ? cmbMovementTypeFilter.SelectedItem.ToString() : null;

            dgvMovements.Rows.Clear();
            foreach (var m in result.Items)
            {
                if (typeFilter != null && !string.Equals(m.MovementType, typeFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                decimal qtyBefore = m.QuantityAfter - m.QuantityDelta;
                int idx = dgvMovements.Rows.Add(
                    m.CreatedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    m.ProductCode,
                    m.ProductName,
                    m.MovementType,
                    qtyBefore.ToString("N0"),
                    (m.QuantityDelta >= 0 ? "+" : string.Empty) + m.QuantityDelta.ToString("N0"),
                    m.QuantityAfter.ToString("N0"),
                    m.UnitCost.ToString("N2"),
                    m.ReferenceNumber ?? string.Empty,
                    m.Notes ?? string.Empty);
                dgvMovements.Rows[idx].Tag = m;
            }
            paginationMovements.SetPagination(result.Page, result.PageSize, result.TotalCount);
        }

        private async Task LoadAdjustmentsAsync()
        {
            string statusFilter = cmbAdjStatusFilter.SelectedIndex > 0 ? cmbAdjStatusFilter.SelectedItem.ToString() : null;
            var result = await _inventoryService.GetAdjustmentsAsync(1, 100, statusFilter);
            _adjustments = result.Items ?? new List<StockAdjustmentDto>();

            string term = searchAdjustments.SearchText.Trim();
            dgvAdjustments.Rows.Clear();
            foreach (var a in _adjustments)
            {
                if (!string.IsNullOrEmpty(term) &&
                    a.AdjustmentNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0 &&
                    (a.Reason == null || a.Reason.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0))
                {
                    continue;
                }
                int idx = dgvAdjustments.Rows.Add(
                    a.AdjustmentNumber,
                    a.AdjustmentDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    a.Reason,
                    a.Lines.Count.ToString(),
                    a.TotalCostImpact.ToString("N2"),
                    a.Status);
                dgvAdjustments.Rows[idx].Tag = a;
            }
            UpdateAdjustmentButtons();
        }

        private void UpdateAdjustmentButtons()
        {
            var selected = dgvAdjustments.SelectedRows.Count > 0
                ? dgvAdjustments.SelectedRows[0].Tag as StockAdjustmentDto
                : null;

            bool isPending = selected != null && string.Equals(selected.Status, "PendingApproval", StringComparison.OrdinalIgnoreCase);
            btnApproveAdjustment.Enabled = isPending;
            btnRejectAdjustment.Enabled = isPending;
        }

        private void dgvStockLevels_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = dgvStockLevels.Rows[e.RowIndex].Tag as ProductDto;
            if (p == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Product Code", p.ProductCode),
                new KeyValuePair<string, string>("Product Name", p.Name),
                new KeyValuePair<string, string>("Category", p.CategoryName),
                new KeyValuePair<string, string>("Quantity On Hand", p.QuantityOnHand.ToString("N0") + " " + p.UnitOfMeasure),
                new KeyValuePair<string, string>("Reorder Level", p.ReorderLevel.ToString("N0")),
                new KeyValuePair<string, string>("Average Cost", "₱" + p.AverageCost.ToString("N2")),
                new KeyValuePair<string, string>("Selling Price", "₱" + p.SellingPrice.ToString("N2")),
                new KeyValuePair<string, string>("Stock Status", p.StockStatus)
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(p.Name, "Stock Level Details", fields);
                dlg.ShowDialog(this);
            }
        }

        private void dgvAdjustments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var a = dgvAdjustments.Rows[e.RowIndex].Tag as StockAdjustmentDto;
            if (a == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Adjustment #", a.AdjustmentNumber),
                new KeyValuePair<string, string>("Date", a.AdjustmentDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
                new KeyValuePair<string, string>("Status", a.Status),
                new KeyValuePair<string, string>("Total Cost Impact", "₱" + a.TotalCostImpact.ToString("N2")),
                new KeyValuePair<string, string>("Reason", a.Reason),
                new KeyValuePair<string, string>("Rejection Reason", string.IsNullOrEmpty(a.RejectionReason) ? "-" : a.RejectionReason)
            };

            var sb = new StringBuilder();
            sb.AppendLine("Adjustment Lines:");
            foreach (var l in a.Lines)
            {
                sb.AppendLine(string.Format(" - {0} ({1}): System {2:N0} -> Counted {3:N0} (Delta {4:+N0;-N0;0})",
                    l.ProductName, l.ProductCode, l.SystemQuantity, l.CountedQuantity, l.QuantityDelta));
            }

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(a.AdjustmentNumber, "Stock Adjustment Details", fields, sb.ToString());
                dlg.ShowDialog(this);
            }
        }

        private void dgvAdjustments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateAdjustmentButtons();
        }

        private async void cmbStockFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _inventoryService == null) return;
            try { await LoadStockLevelsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchStock_SearchChanged(object sender, string text)
        {
            if (_inventoryService == null) return;
            try { await LoadStockLevelsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchMovements_SearchChanged(object sender, string text)
        {
            _movSearch = text;
            _movPage = 1;
            try { await LoadMovementsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbMovementTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _inventoryService == null) return;
            try { await LoadMovementsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvMovements_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var m = dgvMovements.Rows[e.RowIndex].Tag as StockMovementDto;
            if (m == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Date", m.CreatedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
                new KeyValuePair<string, string>("Product Code", m.ProductCode),
                new KeyValuePair<string, string>("Product Name", m.ProductName),
                new KeyValuePair<string, string>("Movement Type", m.MovementType),
                new KeyValuePair<string, string>("Before", (m.QuantityAfter - m.QuantityDelta).ToString("N0")),
                new KeyValuePair<string, string>("Changes", (m.QuantityDelta >= 0 ? "+" : string.Empty) + m.QuantityDelta.ToString("N0")),
                new KeyValuePair<string, string>("After", m.QuantityAfter.ToString("N0")),
                new KeyValuePair<string, string>("Unit Cost", "₱" + m.UnitCost.ToString("N2")),
                new KeyValuePair<string, string>("Reference", string.IsNullOrEmpty(m.ReferenceNumber) ? "-" : m.ReferenceNumber),
                new KeyValuePair<string, string>("Notes", string.IsNullOrEmpty(m.Notes) ? "-" : m.Notes)
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(m.ProductName, "Stock Movement — " + m.MovementType, fields);
                dlg.ShowDialog(this);
            }
        }

        private async void searchAdjustments_SearchChanged(object sender, string text)
        {
            if (_inventoryService == null) return;
            try { await LoadAdjustmentsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbAdjStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _inventoryService == null) return;
            try { await LoadAdjustmentsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void paginationMovements_PageChanged(object sender, PageChangedEventArgs e)
        {
            _movPage = e.Page;
            _movPageSize = e.PageSize;
            try { await LoadMovementsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnNewAdjustment_Click(object sender, EventArgs e)
        {
            var allProducts = await _inventoryService.GetProductsAsync(1, 200, null, null, null, true);
            using (var dlg = new StockAdjustmentDialog())
            {
                dlg.Initialize(_inventoryService, allProducts.Items);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string msg = dlg.CreatedAdjustment != null && dlg.CreatedAdjustment.Status == "Approved"
                        ? "Stock adjustment applied and movement recorded."
                        : "Stock adjustment submitted for approval.";
                    Notify(msg, ToastTone.Success);
                    await LoadStockLevelsAsync();
                    await LoadMovementsAsync();
                    await LoadAdjustmentsAsync();
                }
            }
        }

        private async void btnApproveAdjustment_Click(object sender, EventArgs e)
        {
            if (dgvAdjustments.SelectedRows.Count == 0) return;
            var adj = dgvAdjustments.SelectedRows[0].Tag as StockAdjustmentDto;
            if (adj == null) return;

            loadingOverlay.ShowLoading("Approving stock adjustment...");
            try
            {
                await _inventoryService.ApproveAdjustmentAsync(adj.Id);
                Notify("Adjustment " + adj.AdjustmentNumber + " approved and applied.", ToastTone.Success);
                await LoadStockLevelsAsync();
                await LoadMovementsAsync();
                await LoadAdjustmentsAsync();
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

        private async void btnRejectAdjustment_Click(object sender, EventArgs e)
        {
            if (dgvAdjustments.SelectedRows.Count == 0) return;
            var adj = dgvAdjustments.SelectedRows[0].Tag as StockAdjustmentDto;
            if (adj == null) return;

            if (!UiHelpers.ConfirmDestructiveAction(this, "reject", adj.AdjustmentNumber))
            {
                return;
            }

            loadingOverlay.ShowLoading("Rejecting stock adjustment...");
            try
            {
                await _inventoryService.RejectAdjustmentAsync(adj.Id, "Rejected by approver.");
                Notify("Adjustment " + adj.AdjustmentNumber + " rejected.", ToastTone.Info);
                await LoadAdjustmentsAsync();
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

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null)
            {
                _showToast(message, tone);
            }
        }
    }
}
