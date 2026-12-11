using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Inventory;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Inventory
{
    public partial class StockAdjustmentDialog : Form
    {
        private InventoryApiService _inventoryService;
        private List<ProductDto> _products = new List<ProductDto>();

        public StockAdjustmentDto CreatedAdjustment { get; private set; }

        public StockAdjustmentDialog()
        {
            InitializeComponent();
        }

        public void Initialize(InventoryApiService inventoryService, List<ProductDto> products)
        {
            _inventoryService = inventoryService;
            _products = products ?? new List<ProductDto>();

            cmbProduct.DataSource = _products;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
            UpdateCurrentStockLabel();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCurrentStockLabel();
        }

        private void UpdateCurrentStockLabel()
        {
            var prod = cmbProduct.SelectedItem as ProductDto;
            if (prod == null)
            {
                lblCurrentStock.Text = "Current Stock: 0";
                return;
            }

            lblCurrentStock.Text = string.Format("Current Stock: {0:N0} {1}", Math.Truncate(prod.QuantityOnHand), prod.UnitOfMeasure);
            numCounted.Value = prod.QuantityOnHand < 0 ? 0 : Math.Truncate(prod.QuantityOnHand);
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
            txtReason.ClearError();

            var prod = cmbProduct.SelectedItem as ProductDto;
            if (prod == null)
            {
                lblError.Text = "Please select a product.";
                lblError.Visible = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(txtReason.InputText))
            {
                txtReason.ErrorMessage = "Adjustment reason is required.";
                return;
            }
            if (numCounted.Value == prod.QuantityOnHand)
            {
                lblError.Text = "Counted quantity matches current stock. No change to record.";
                lblError.Visible = true;
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Submitting stock adjustment...");
            try
            {
                var req = new CreateStockAdjustmentRequest
                {
                    Reason = txtReason.InputText.Trim(),
                    Lines = new List<CreateStockAdjustmentLineRequest>
                    {
                        new CreateStockAdjustmentLineRequest
                        {
                            ProductId = prod.Id,
                            CountedQuantity = numCounted.Value,
                            LineReason = txtReason.InputText.Trim()
                        }
                    }
                };

                CreatedAdjustment = await _inventoryService.CreateAdjustmentAsync(req);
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
