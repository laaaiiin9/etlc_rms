using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Purchasing
{
    public partial class GoodsReceiptDialog : Form
    {
        private PurchasingApiService _purchasingService;
        private PurchaseOrderDto _order;

        public GoodsReceiptDialog()
        {
            InitializeComponent();
        }

        public void Initialize(PurchasingApiService purchasingService, PurchaseOrderDto order, bool canApproveOverReceive)
        {
            _purchasingService = purchasingService;
            _order = order;

            lblTitle.Text = "Receive Goods — " + order.OrderNumber;
            lblSupplier.Text = "Supplier: " + order.SupplierName;
            chkOverReceive.Visible = canApproveOverReceive;

            dgvLines.Rows.Clear();
            foreach (var line in order.Lines)
            {
                int idx = dgvLines.Rows.Add(
                    line.ProductName,
                    line.OrderedQuantity.ToString("0"),
                    line.ReceivedQuantity.ToString("0"),
                    line.PendingQuantity.ToString("0"),
                    "0",
                    "0");
                dgvLines.Rows[idx].Tag = line;
            }
        }

        private void dgvLines_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvLines.Rows[e.RowIndex];
            var poLine = row.Tag as PurchaseOrderLineDto;
            if (poLine == null) return;

            if (e.ColumnIndex == 4 || e.ColumnIndex == 5)
            {
                decimal damaged = Math.Max(0m, ParseDecimal(row.Cells[4].Value));
                decimal missing = Math.Max(0m, ParseDecimal(row.Cells[5].Value));
                decimal accepted = Math.Max(0m, poLine.PendingQuantity - damaged - missing);

                row.Cells[3].Value = accepted.ToString("0");
                row.Cells[4].Value = damaged.ToString("0");
                row.Cells[5].Value = missing.ToString("0");
            }
            else if (e.ColumnIndex == 3)
            {
                decimal accepted = Math.Max(0m, ParseDecimal(row.Cells[3].Value));
                row.Cells[3].Value = accepted.ToString("0");
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_purchasingService == null || _order == null) return;

            lblError.Visible = false;
            var lines = new List<GoodsReceiptLineRequest>();

            foreach (DataGridViewRow row in dgvLines.Rows)
            {
                var poLine = row.Tag as PurchaseOrderLineDto;
                if (poLine == null) continue;

                decimal accepted = ParseDecimal(row.Cells[3].Value);
                decimal damaged = ParseDecimal(row.Cells[4].Value);
                decimal missing = ParseDecimal(row.Cells[5].Value);

                lines.Add(new GoodsReceiptLineRequest
                {
                    PurchaseOrderLineId = poLine.Id,
                    AcceptedQuantity = accepted,
                    DamagedQuantity = damaged,
                    MissingQuantity = missing
                });
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Recording goods receipt...");
            try
            {
                await _purchasingService.CreateReceiptAsync(new CreateGoodsReceiptRequest
                {
                    PurchaseOrderId = _order.Id,
                    DeliveryNoteNumber = txtDeliveryNote.InputText.Trim(),
                    ApproveOverReceive = chkOverReceive.Checked,
                    Lines = lines
                });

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

        private static decimal ParseDecimal(object value)
        {
            if (value == null) return 0m;
            decimal parsed;
            return decimal.TryParse(value.ToString(), out parsed) ? Math.Truncate(parsed) : 0m;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
