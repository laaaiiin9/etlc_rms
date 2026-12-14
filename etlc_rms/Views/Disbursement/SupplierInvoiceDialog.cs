using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Disbursement;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Disbursement
{
    public partial class SupplierInvoiceDialog : Form
    {
        private DisbursementApiService _service;
        private List<PurchaseOrderDto> _allOrders = new List<PurchaseOrderDto>();
        private List<GoodsReceiptDto> _allReceipts = new List<GoodsReceiptDto>();

        public SupplierInvoiceDto CreatedInvoice { get; private set; }

        public SupplierInvoiceDialog()
        {
            InitializeComponent();
        }

        public void Initialize(
            DisbursementApiService service,
            List<SupplierDto> suppliers,
            List<PurchaseOrderDto> orders,
            List<GoodsReceiptDto> receipts)
        {
            _service = service;
            _allOrders = orders ?? new List<PurchaseOrderDto>();
            _allReceipts = receipts ?? new List<GoodsReceiptDto>();

            cmbSupplier.DataSource = suppliers;
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";

            dtpInvoiceDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(30);
            RefreshLinkedDropdowns();
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshLinkedDropdowns();
        }

        private void RefreshLinkedDropdowns()
        {
            var sup = cmbSupplier.SelectedItem as SupplierDto;
            if (sup == null) return;

            dtpDueDate.Value = dtpInvoiceDate.Value.AddDays(sup.PaymentTermsDays > 0 ? sup.PaymentTermsDays : 30);

            var poList = new List<PurchaseOrderDto> { new PurchaseOrderDto { Id = 0, OrderNumber = "(None)" } };
            poList.AddRange(_allOrders.Where(o => o.SupplierId == sup.Id));
            cmbPo.DataSource = poList;
            cmbPo.DisplayMember = "OrderNumber";
            cmbPo.ValueMember = "Id";

            var grList = new List<GoodsReceiptDto> { new GoodsReceiptDto { Id = 0, ReceiptNumber = "(None)" } };
            grList.AddRange(_allReceipts.Where(r => string.Equals(r.SupplierName, sup.Name, StringComparison.OrdinalIgnoreCase)));
            cmbGr.DataSource = grList;
            cmbGr.DisplayMember = "ReceiptNumber";
            cmbGr.ValueMember = "Id";
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_service == null) return;
            lblError.Visible = false;
            txtInvoiceNo.ClearError();

            if (string.IsNullOrWhiteSpace(txtInvoiceNo.InputText))
            {
                txtInvoiceNo.ErrorMessage = "Supplier invoice # is required.";
                return;
            }
            if (cmbSupplier.SelectedValue == null)
            {
                lblError.Text = "Please select a supplier.";
                lblError.Visible = true;
                return;
            }
            if (numAmount.Value <= 0)
            {
                lblError.Text = "Invoiced amount must be greater than zero.";
                lblError.Visible = true;
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Recording supplier invoice...");
            try
            {
                int poId = cmbPo.SelectedValue is int ? (int)cmbPo.SelectedValue : 0;
                int grId = cmbGr.SelectedValue is int ? (int)cmbGr.SelectedValue : 0;

                CreatedInvoice = await _service.CreateInvoiceAsync(new CreateSupplierInvoiceRequest
                {
                    InvoiceNumber = txtInvoiceNo.InputText.Trim(),
                    SupplierId = (int)cmbSupplier.SelectedValue,
                    PurchaseOrderId = poId > 0 ? (int?)poId : null,
                    GoodsReceiptId = grId > 0 ? (int?)grId : null,
                    InvoiceDateUtc = dtpInvoiceDate.Value.ToUniversalTime(),
                    DueDateUtc = dtpDueDate.Value.ToUniversalTime(),
                    InvoicedAmount = numAmount.Value,
                    DiscrepancyNotes = txtNotes.InputText.Trim()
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
