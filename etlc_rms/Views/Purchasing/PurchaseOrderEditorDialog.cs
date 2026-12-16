using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Inventory;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Purchasing
{
    public partial class PurchaseOrderEditorDialog : Form
    {
        private PurchasingApiService _purchasingService;
        private readonly List<DraftLine> _lines = new List<DraftLine>();

        public PurchaseOrderEditorDialog()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvLines);
        }

        public void Initialize(PurchasingApiService purchasingService, List<SupplierDto> suppliers, List<ProductDto> products)
        {
            _purchasingService = purchasingService;

            cmbSupplier.DataSource = suppliers;
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";

            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";

            dtpExpected.MinDate = DateTime.Today;
            dtpExpected.Value = DateTime.Today.AddDays(7);
            UpdateProductCost();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProductCost();
        }

        private void UpdateProductCost()
        {
            var prod = cmbProduct.SelectedItem as ProductDto;
            if (prod != null)
            {
                numUnitCost.Value = prod.AverageCost < 0 ? 0 : prod.AverageCost;
            }
        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {
            var prod = cmbProduct.SelectedItem as ProductDto;
            if (prod == null || numQty.Value <= 0) return;

            var existing = _lines.FirstOrDefault(l => l.ProductId == prod.Id);
            if (existing != null)
            {
                existing.Quantity += numQty.Value;
                existing.UnitCost = numUnitCost.Value;
            }
            else
            {
                _lines.Add(new DraftLine
                {
                    ProductId = prod.Id,
                    ProductName = prod.Name,
                    Quantity = numQty.Value,
                    UnitCost = numUnitCost.Value
                });
            }

            RefreshGrid();
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvLines.SelectedRows.Count == 0) return;
            var line = dgvLines.SelectedRows[0].Tag as DraftLine;
            if (line != null)
            {
                _lines.Remove(line);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            dgvLines.Rows.Clear();
            decimal total = 0m;
            foreach (var l in _lines)
            {
                decimal lineTotal = decimal.Round(l.Quantity * l.UnitCost, 2);
                total += lineTotal;
                int idx = dgvLines.Rows.Add(l.ProductName, l.Quantity.ToString("N0"), l.UnitCost.ToString("N2"), lineTotal.ToString("N2"));
                dgvLines.Rows[idx].Tag = l;
            }
            lblTotal.Text = "Total: ₱" + total.ToString("N2");
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_purchasingService == null) return;

            lblError.Visible = false;
            if (cmbSupplier.SelectedValue == null)
            {
                lblError.Text = "Please select a supplier.";
                lblError.Visible = true;
                return;
            }
            if (dtpExpected.Value.Date < DateTime.Today)
            {
                lblError.Text = "Expected delivery date cannot be in the past.";
                lblError.Visible = true;
                return;
            }
            if (_lines.Count == 0)
            {
                lblError.Text = "Add at least one product line.";
                lblError.Visible = true;
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Creating purchase order...");
            try
            {
                var req = new SavePurchaseOrderRequest
                {
                    SupplierId = (int)cmbSupplier.SelectedValue,
                    ExpectedDeliveryDateUtc = DateTime.SpecifyKind(dtpExpected.Value.Date, DateTimeKind.Utc),
                    Notes = txtNotes.InputText.Trim(),
                    Lines = _lines.Select(l => new PurchaseOrderLineRequest
                    {
                        ProductId = l.ProductId,
                        OrderedQuantity = l.Quantity,
                        UnitCost = l.UnitCost
                    }).ToList()
                };

                await _purchasingService.CreateOrderAsync(req);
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

        private sealed class DraftLine
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitCost { get; set; }
        }
    }
}
