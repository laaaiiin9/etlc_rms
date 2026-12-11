using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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

        private List<CategoryDto> _categories = new List<CategoryDto>();
        private List<ProductDto> _products = new List<ProductDto>();

        private int _prodPage = 1;
        private int _prodPageSize = 25;
        private string _prodSearch = string.Empty;
        private string _catSearch = string.Empty;
        private bool _bindingFilters;

        public ProductsView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvProducts);
            UiHelpers.ConfigureGridDefaults(dgvCategories);
            cmbProdStatusFilter.SelectedIndex = 0;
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

            loadingOverlay.ShowLoading("Loading products and categories...");
            try
            {
                await LoadCategoriesAsync();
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
            bool canManageCategories = _session != null && _session.HasPermission(Permissions.Categories.Manage);

            btnAddProduct.Visible = canManageProducts;
            btnEditProduct.Visible = canManageProducts;
            btnArchiveProduct.Visible = canManageProducts;
            btnRestoreProduct.Visible = canManageProducts;
            btnAddCategory.Visible = canManageCategories;
            btnEditCategory.Visible = canManageCategories;
            btnArchiveCategory.Visible = canManageCategories;
            btnRestoreCategory.Visible = canManageCategories;
        }

        private async Task LoadCategoriesAsync()
        {
            if (_session != null && !_session.HasPermission(Permissions.Categories.View))
            {
                return;
            }

            _categories = await _inventoryService.GetCategoriesAsync(_catSearch, false, chkShowArchivedCategories.Checked);
            dgvCategories.Rows.Clear();
            foreach (var c in _categories)
            {
                string statusText = c.IsDeleted ? "Archived" : (c.IsActive ? "Active" : "Inactive");
                int idx = dgvCategories.Rows.Add(c.Code, c.Name, c.Description ?? string.Empty, statusText);
                dgvCategories.Rows[idx].Tag = c;
                if (c.IsDeleted)
                {
                    dgvCategories.Rows[idx].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }
            BindCategoryFilterDropdown();
            UpdateCategoryButtons();
        }

        private void BindCategoryFilterDropdown()
        {
            _bindingFilters = true;
            try
            {
                int selectedId = 0;
                var current = cmbFilterCategory.SelectedItem as CategoryDto;
                if (current != null) selectedId = current.Id;

                var list = new List<CategoryDto> { new CategoryDto { Id = 0, Name = "All Categories" } };
                list.AddRange(_categories.Where(c => !c.IsDeleted));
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
            int? catId = null;
            var selCat = cmbFilterCategory.SelectedItem as CategoryDto;
            if (selCat != null && selCat.Id > 0) catId = selCat.Id;

            bool activeOnly = cmbProdStatusFilter.SelectedIndex == 1;
            var result = await _inventoryService.GetProductsAsync(
                _prodPage, _prodPageSize, _prodSearch, catId, null, activeOnly, chkShowArchivedProducts.Checked);
            _products = result.Items ?? new List<ProductDto>();

            if (cmbProdStatusFilter.SelectedIndex == 2)
            {
                _products = _products.Where(p => !p.IsActive && !p.IsDeleted).ToList();
            }

            dgvProducts.Rows.Clear();
            foreach (var p in _products)
            {
                string statusText = p.IsDeleted ? "Archived" : (p.IsActive ? "Active" : "Inactive");
                int idx = dgvProducts.Rows.Add(
                    p.ProductCode,
                    p.Barcode ?? string.Empty,
                    p.Name,
                    p.CategoryName,
                    p.SellingPrice.ToString("N2"),
                    p.AverageCost.ToString("N2"),
                    p.QuantityOnHand.ToString("N0"),
                    p.StockStatus,
                    statusText);
                dgvProducts.Rows[idx].Tag = p;
                if (p.IsDeleted)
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
            btnViewProduct.Enabled = has;
            btnEditProduct.Enabled = has && !selected.IsDeleted;
            btnArchiveProduct.Enabled = has && !selected.IsDeleted;
            btnRestoreProduct.Enabled = has && selected.IsDeleted;
        }

        private void UpdateCategoryButtons()
        {
            var selected = dgvCategories.SelectedRows.Count > 0 ? dgvCategories.SelectedRows[0].Tag as CategoryDto : null;
            bool has = selected != null;
            btnEditCategory.Enabled = has && !selected.IsDeleted;
            btnArchiveCategory.Enabled = has && !selected.IsDeleted;
            btnRestoreCategory.Enabled = has && selected.IsDeleted;
        }

        private void ShowProductDetails(ProductDto p)
        {
            if (p == null) return;
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("ID", p.Id.ToString()),
                new KeyValuePair<string, string>("Product Code", p.ProductCode),
                new KeyValuePair<string, string>("Barcode", string.IsNullOrEmpty(p.Barcode) ? "-" : p.Barcode),
                new KeyValuePair<string, string>("Name", p.Name),
                new KeyValuePair<string, string>("Category", p.CategoryName),
                new KeyValuePair<string, string>("Unit", p.UnitOfMeasure),
                new KeyValuePair<string, string>("Selling Price", "₱" + p.SellingPrice.ToString("N2")),
                new KeyValuePair<string, string>("Average Cost", "₱" + p.AverageCost.ToString("N2")),
                new KeyValuePair<string, string>("Quantity On Hand", p.QuantityOnHand.ToString("N0")),
                new KeyValuePair<string, string>("Reorder Level", p.ReorderLevel.ToString("N0")),
                new KeyValuePair<string, string>("Stock Status", p.StockStatus),
                new KeyValuePair<string, string>("Taxable (VAT)", p.IsTaxable ? "Yes" : "No"),
                new KeyValuePair<string, string>("Status", p.IsDeleted ? "Archived" : (p.IsActive ? "Active" : "Inactive"))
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

        private async void chkShowArchivedProducts_CheckedChanged(object sender, EventArgs e)
        {
            if (_inventoryService == null) return;
            _prodPage = 1;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void searchCategories_SearchChanged(object sender, string text)
        {
            _catSearch = text;
            try { await LoadCategoriesAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void chkShowArchivedCategories_CheckedChanged(object sender, EventArgs e)
        {
            if (_inventoryService == null) return;
            try { await LoadCategoriesAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var c = dgvCategories.Rows[e.RowIndex].Tag as CategoryDto;
            if (c == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("ID", c.Id.ToString()),
                new KeyValuePair<string, string>("Code", c.Code),
                new KeyValuePair<string, string>("Name", c.Name),
                new KeyValuePair<string, string>("Description", string.IsNullOrEmpty(c.Description) ? "-" : c.Description),
                new KeyValuePair<string, string>("Status", c.IsDeleted ? "Archived" : (c.IsActive ? "Active" : "Inactive"))
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(c.Name, "Category Details", fields);
                dlg.ShowDialog(this);
            }
        }

        private async void paginationProducts_PageChanged(object sender, PageChangedEventArgs e)
        {
            _prodPage = e.Page;
            _prodPageSize = e.PageSize;
            try { await LoadProductsAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e) { UpdateProductButtons(); }
        private void dgvCategories_SelectionChanged(object sender, EventArgs e) { UpdateCategoryButtons(); }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ShowProductDetails(dgvProducts.Rows[e.RowIndex].Tag as ProductDto);
        }

        private void btnViewProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            ShowProductDetails(dgvProducts.SelectedRows[0].Tag as ProductDto);
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var dlg = new ProductEditorDialog())
            {
                dlg.Initialize(_inventoryService, _categories);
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
                dlg.Initialize(_inventoryService, _categories, product);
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

            if (!UiHelpers.ConfirmDestructiveAction(this, "archive", product.Name)) return;

            try
            {
                await _inventoryService.ArchiveProductAsync(product.Id);
                Notify("Product archived.", ToastTone.Success);
                await LoadProductsAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            var product = dgvProducts.SelectedRows[0].Tag as ProductDto;
            if (product == null || !product.IsDeleted) return;

            try
            {
                await _inventoryService.RestoreProductAsync(product.Id);
                Notify("Product (and parent category if archived) restored.", ToastTone.Success);
                await LoadCategoriesAsync();
                await LoadProductsAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnAddCategory_Click(object sender, EventArgs e)
        {
            using (var dlg = new CategoryEditorDialog())
            {
                dlg.Initialize(_inventoryService);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Category created.", ToastTone.Success);
                    await LoadCategoriesAsync();
                }
            }
        }

        private async void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            var category = dgvCategories.SelectedRows[0].Tag as CategoryDto;
            if (category == null) return;

            using (var dlg = new CategoryEditorDialog())
            {
                dlg.Initialize(_inventoryService, category);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Category updated.", ToastTone.Success);
                    await LoadCategoriesAsync();
                }
            }
        }

        private async void btnArchiveCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            var category = dgvCategories.SelectedRows[0].Tag as CategoryDto;
            if (category == null) return;

            if (!UiHelpers.ConfirmDestructiveAction(this, "archive", category.Name)) return;

            try
            {
                await _inventoryService.ArchiveCategoryAsync(category.Id);
                Notify("Category archived.", ToastTone.Success);
                await LoadCategoriesAsync();
            }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            var category = dgvCategories.SelectedRows[0].Tag as CategoryDto;
            if (category == null || !category.IsDeleted) return;

            try
            {
                await _inventoryService.RestoreCategoryAsync(category.Id);
                Notify("Category and connected products restored.", ToastTone.Success);
                await LoadCategoriesAsync();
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
