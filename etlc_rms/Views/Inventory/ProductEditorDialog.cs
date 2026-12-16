using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Inventory;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Inventory
{
    public partial class ProductEditorDialog : Form
    {
        private InventoryApiService _inventoryService;
        private ProductDto _editing;

        public ProductEditorDialog()
        {
            InitializeComponent();
        }

        public void Initialize(InventoryApiService inventoryService, List<CategoryDto> categories, ProductDto editing = null)
        {
            _inventoryService = inventoryService;
            _editing = editing;

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            if (_editing != null)
            {
                Text = "Edit Product";
                lblTitle.Text = "Edit Product #" + _editing.Id;
                txtName.InputText = _editing.Name;
                SelectUnit(_editing.UnitOfMeasure);
                cmbCategory.SelectedValue = _editing.CategoryId;
                numPrice.Value = ClampDecimal(_editing.SellingPrice, numPrice.Minimum, numPrice.Maximum);
                numCost.Value = ClampDecimal(_editing.AverageCost, numCost.Minimum, numCost.Maximum);
                numCost.Enabled = false; // Weighted average cost updates via goods receiving
                numReorder.Value = ClampDecimal(Math.Truncate(_editing.ReorderLevel), numReorder.Minimum, numReorder.Maximum);
                chkTaxable.Checked = _editing.IsTaxable;
            }
            else
            {
                Text = "Add Product";
                lblTitle.Text = "Add Product";
                SelectUnit("unit");
                numCost.Enabled = true;
                chkTaxable.Checked = true;
            }
        }

        private void SelectUnit(string unit)
        {
            string normalized = string.IsNullOrWhiteSpace(unit) ? "unit" : unit.Trim().ToLowerInvariant();
            for (int i = 0; i < cmbUnit.Items.Count; i++)
            {
                if (string.Equals(cmbUnit.Items[i].ToString(), normalized, StringComparison.OrdinalIgnoreCase))
                {
                    cmbUnit.SelectedIndex = i;
                    return;
                }
            }
            cmbUnit.SelectedIndex = 0;
        }

        private static decimal ClampDecimal(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_inventoryService == null)
            {
                return;
            }

            lblError.Visible = false;
            txtName.ClearError();

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtName.InputText))
            {
                txtName.ErrorMessage = "Product name is required.";
                valid = false;
            }
            if (cmbCategory.SelectedValue == null)
            {
                lblError.Text = "Please select a section (Appliances or Home Furniture).";
                lblError.Visible = true;
                valid = false;
            }
            if (numPrice.Value <= 0m)
            {
                lblError.Text = "Selling price must be greater than 0.00.";
                lblError.Visible = true;
                valid = false;
            }
            else if (numCost.Value <= 0m)
            {
                lblError.Text = "Initial unit cost must be greater than 0.00.";
                lblError.Visible = true;
                valid = false;
            }
            else if (numReorder.Value <= 0m)
            {
                lblError.Text = "Reorder level must be greater than 0.";
                lblError.Visible = true;
                valid = false;
            }
            if (!valid)
            {
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving product...");
            try
            {
                var req = new SaveProductRequest
                {
                    ProductCode = _editing != null ? _editing.ProductCode : string.Empty,
                    Barcode = null,
                    Name = txtName.InputText.Trim(),
                    CategoryId = (int)cmbCategory.SelectedValue,
                    UnitOfMeasure = cmbUnit.SelectedItem != null ? cmbUnit.SelectedItem.ToString() : "unit",
                    SellingPrice = numPrice.Value,
                    AverageCost = numCost.Value,
                    ReorderLevel = Math.Truncate(numReorder.Value),
                    IsTaxable = chkTaxable.Checked,
                    IsActive = _editing != null ? (_editing.IsActive && !_editing.IsDeleted) : true
                };

                if (_editing == null)
                {
                    await _inventoryService.CreateProductAsync(req);
                }
                else
                {
                    await _inventoryService.UpdateProductAsync(_editing.Id, req);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ApiException ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
            finally
            {
                btnSave.Enabled = true;
                loadingOverlay.HideLoading();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
