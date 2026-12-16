using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
    public partial class ProductsView : UserControl, IModuleView
    {
        private InventoryApiService _inventoryService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        private List<CategoryDto> _sections = new List<CategoryDto>();
        private List<ProductDto> _products = new List<ProductDto>();

        private int _prodPage = 1;
        private int _prodPageSize = 25;
        private string _prodSearch = string.Empty;
        private bool _bindingFilters;

        public ProductsView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvProducts);
            cmbProdStatusFilter.SelectedIndex = cmbProdStatusFilter.Items.Count > 2 ? 2 : 0; // All Status
        }

        public string PageTitle
        {
            get { return "Products"; }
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

            loadingOverlay.ShowLoading("Loading products...");
            try
            {
                await LoadSectionsAsync();
                await LoadProductsAsync();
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
            bool canManageProducts = _session != null && _session.HasPermission(Permissions.Products.Manage);

            btnAddProduct.Visible = canManageProducts;
            btnEditProduct.Visible = canManageProducts;
            btnArchiveProduct.Visible = false;
            btnRestoreProduct.Visible = false;

            if (canManageProducts)
            {
                UiHelpers.AttachInlineStatusToggle<ProductDto>(
                    dgvProducts,
                    "colProdToggle",
                    p => p.IsActive && !p.IsDeleted,
                    p => p.Name,
                    async p =>
                    {
                        try
                        {
                            await _inventoryService.ArchiveProductAsync(p.Id);
                            Notify("Product deactivated.", ToastTone.Success);
                            await LoadProductsAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    },
                    async p =>
                    {
                        try
                        {
                            await _inventoryService.RestoreProductAsync(p.Id);
                            Notify("Product activated.", ToastTone.Success);
                            await LoadProductsAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    });
            }
        }

        private async Task LoadSectionsAsync()
        {
            _sections = await _inventoryService.GetCategoriesAsync(null, true, false);
            BindSectionFilterDropdown();
        }

        private void BindSectionFilterDropdown()
        {
            _bindingFilters = true;
            try
            {
                int selectedId = 0;
                var current = cmbFilterCategory.SelectedItem as CategoryDto;
                if (current != null) selectedId = current.Id;

                var list = new List<CategoryDto> { new CategoryDto { Id = 0, Name = "All Sections" } };
                list.AddRange(_sections);
                cmbFilterCategory.DataSource = null;
                cmbFilterCategory.DataSource = list;
                cmbFilterCategory.DisplayMember = "Name";
                cmbFilterCategory.ValueMember = "Id";
                cmbFilterCategory.SelectedValue = selectedId;
                if (cmbFilterCategory.SelectedIndex < 0) cmbFilterCategory.SelectedIndex = 0;
            }
            finally
            {
                _bindingFilters = false;
            }
        }

        private async Task LoadProductsAsync()
        {
            int? sectionId = null;
            var selSec = cmbFilterCategory.SelectedItem as CategoryDto;
            if (selSec != null && selSec.Id > 0) sectionId = selSec.Id;

            string statusSel = (cmbProdStatusFilter.SelectedItem ?? string.Empty).ToString();
            bool activeOnly = string.Equals(statusSel, "Active", StringComparison.OrdinalIgnoreCase);
            bool inactiveOnly = string.Equals(statusSel, "Inactive", StringComparison.OrdinalIgnoreCase);
            bool includeArchived = !activeOnly;

            var result = await _inventoryService.GetProductsAsync(
                _prodPage, _prodPageSize, _prodSearch, sectionId, null, activeOnly, includeArchived);
            _products = result.Items ?? new List<ProductDto>();

            if (inactiveOnly)
            {
                _products = _products.Where(p => p.IsDeleted || !p.IsActive).ToList();
            }

            dgvProducts.Rows.Clear();
            foreach (var p in _products)
            {
                bool inactive = p.IsDeleted || !p.IsActive;
                int idx = dgvProducts.Rows.Add(
                    p.Id.ToString(),
                    p.Name,
                    p.CategoryName,
                    p.SellingPrice.ToString("N2"),
                    p.AverageCost.ToString("N2"),
                    p.QuantityOnHand.ToString("N0"),
                    p.StockStatus,
                    inactive ? "Inactive" : "Active");
                dgvProducts.Rows[idx].Tag = p;
                if (inactive)
                {
                    dgvProducts.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }

            paginationProducts.SetPagination(result.Page, result.PageSize, result.TotalCount);
            emptyProducts.Visible = _products.Count == 0;
            dgvProducts.Visible = _products.Count > 0;
            UpdateProductButtons();
        }

        private void UpdateProductButtons()
        {
            var selected = dgvProducts.SelectedRows.Count > 0 ? dgvProducts.SelectedRows[0].Tag as ProductDto : null;
            bool has = selected != null;
            bool inactive = has && (selected.IsDeleted || !selected.IsActive);
            btnEditProduct.Enabled = has && !inactive;
            btnArchiveProduct.Enabled = has && !inactive;
            btnRestoreProduct.Enabled = has && inactive;
        }

        private void ShowProductDetails(ProductDto p)
        {
            if (p == null) return;
            bool inactive = p.IsDeleted || !p.IsActive;
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Product ID", p.Id.ToString()),
                new KeyValuePair<string, string>("Name", p.Name),
                new KeyValuePair<string, string>("Section", p.CategoryName),
                new KeyValuePair<string, string>("Unit", p.UnitOfMeasure),
                new KeyValuePair<string, string>("Selling Price", "₱" + p.SellingPrice.ToString("N2")),
                new KeyValuePair<string, string>("Average Cost", "₱" + p.AverageCost.ToString("N2")),
                new KeyValuePair<string, string>("Quantity On Hand", p.QuantityOnHand.ToString("N0")),
                new KeyValuePair<string, string>("Reorder Level", p.ReorderLevel.ToString("N0")),
                new KeyValuePair<string, string>("Stock Status", p.StockStatus),
                new KeyValuePair<string, string>("Taxable (VAT)", p.IsTaxable ? "Yes" : "No"),
                new KeyValuePair<string, string>("Status", inactive ? "Inactive" : "Active")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(p.Name, "Product Details", fields);
                dlg.ShowDialog(this);
            }
        }

        private async void searchProducts_SearchChanged(object sender, string text)
        {
            _prodSearch = text;
            _prodPage = 1;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_bindingFilters || _inventoryService == null) return;
            _prodPage = 1;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void cmbProdStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_inventoryService == null) return;
            _prodPage = 1;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void paginationProducts_PageChanged(object sender, PageChangedEventArgs e)
        {
            _prodPage = e.Page;
            _prodPageSize = e.PageSize;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e) { UpdateProductButtons(); }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ShowProductDetails(dgvProducts.Rows[e.RowIndex].Tag as ProductDto);
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var dlg = new ProductEditorDialog())
            {
                dlg.Initialize(_inventoryService, _sections);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Product created.", ToastTone.Success);
                    await LoadProductsAsync();
                }
            }
        }

        private async void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            var product = dgvProducts.SelectedRows[0].Tag as ProductDto;
            if (product == null) return;

            using (var dlg = new ProductEditorDialog())
            {
                dlg.Initialize(_inventoryService, _sections, product);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Product updated.", ToastTone.Success);
                    await LoadProductsAsync();
                }
            }
        }

        private async void btnArchiveProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            var product = dgvProducts.SelectedRows[0].Tag as ProductDto;
            if (product == null) return;

            if (!UiHelpers.ConfirmDestructiveAction(this, "deactivate", product.Name)) return;

            try
            {
                await _inventoryService.ArchiveProductAsync(product.Id);
                Notify("Product deactivated.", ToastTone.Success);
                await LoadProductsAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            var product = dgvProducts.SelectedRows[0].Tag as ProductDto;
            if (product == null) return;

            try
            {
                await _inventoryService.RestoreProductAsync(product.Id);
                Notify("Product restored.", ToastTone.Success);
                await LoadProductsAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null) _showToast(message, tone);
        }
    }
}
