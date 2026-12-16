using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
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
        private bool _syncingDropdowns;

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

            _syncingDropdowns = true;
            try
            {
                dtpDueDate.Value = dtpInvoiceDate.Value.AddDays(sup.PaymentTermsDays > 0 ? sup.PaymentTermsDays : 30);

                var poList = new List<PurchaseOrderDto> { new PurchaseOrderDto { Id = 0, OrderNumber = "(None)" } };
                poList.AddRange(_allOrders.Where(o =>
                    o.SupplierId == sup.Id &&
                    !string.Equals(o.Status, "Received", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(o.Status, "Closed", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(o.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)));
                cmbPo.DataSource = poList;
                cmbPo.DisplayMember = "OrderNumber";
                cmbPo.ValueMember = "Id";

                var openPoIds = new HashSet<int>(poList.Where(p => p.Id > 0).Select(p => p.Id));
                var grList = new List<GoodsReceiptDto> { new GoodsReceiptDto { Id = 0, ReceiptNumber = "(None)" } };
                grList.AddRange(_allReceipts.Where(r =>
                    string.Equals(r.SupplierName, sup.Name, StringComparison.OrdinalIgnoreCase) &&
                    openPoIds.Contains(r.PurchaseOrderId)));
                cmbGr.DataSource = grList;
                cmbGr.DisplayMember = "ReceiptNumber";
                cmbGr.ValueMember = "Id";
            }
            finally
            {
                _syncingDropdowns = false;
            }

            UpdateMatchSummary();
        }

        private void cmbPo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingDropdowns) return;
            var po = cmbPo.SelectedItem as PurchaseOrderDto;
            if (po != null && po.Id > 0 && po.TotalAmount > 0m)
            {
                decimal amt = po.TotalAmount;
                if (amt < numAmount.Minimum) amt = numAmount.Minimum;
                if (amt > numAmount.Maximum) amt = numAmount.Maximum;
                numAmount.Value = amt;
            }
            UpdateMatchSummary();
        }

        private void cmbGr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingDropdowns) return;

            var gr = cmbGr.SelectedItem as GoodsReceiptDto;
            if (gr != null && gr.Id > 0)
            {
                _syncingDropdowns = true;
                try
                {
                    cmbPo.SelectedValue = gr.PurchaseOrderId;
                }
                finally
                {
                    _syncingDropdowns = false;
                }
            }

            UpdateMatchSummary();
        }

        private void numAmount_ValueChanged(object sender, EventArgs e)
        {
            UpdateMatchSummary();
        }

        private void UpdateMatchSummary()
        {
            var po = cmbPo.SelectedItem as PurchaseOrderDto;
            var gr = cmbGr.SelectedItem as GoodsReceiptDto;
            decimal invoiced = numAmount.Value;

            if (gr != null && gr.Id > 0)
            {
                decimal acceptedPayable = decimal.Round(gr.Lines.Sum(l => l.AcceptedQuantity * l.UnitCost), 2);
                decimal damagedQty = gr.Lines.Sum(l => l.DamagedQuantity);
                decimal missingQty = gr.Lines.Sum(l => l.MissingQuantity);
                decimal unreceivedValue = decimal.Round(gr.Lines.Sum(l => (l.DamagedQuantity + l.MissingQuantity) * l.UnitCost), 2);
                decimal poTotal = po != null && po.Id > 0 ? po.TotalAmount : 0m;

                string line1 = poTotal > 0m
                    ? string.Format("PO Total: ₱{0:N2}  |  GR Accepted Payable: ₱{1:N2}", poTotal, acceptedPayable)
                    : string.Format("GR Accepted Payable: ₱{0:N2}", acceptedPayable);

                string shortagePart = (damagedQty > 0m || missingQty > 0m)
                    ? string.Format("Dmg/Miss: {0:N0}/{1:N0} (₱{2:N2})  |  ", damagedQty, missingQty, unreceivedValue)
                    : string.Empty;

                if (invoiced <= 0m)
                {
                    lblMatchSummary.Text = line1 + Environment.NewLine + shortagePart + "Enter Invoiced Amount to check 3-Way Match.";
                    lblMatchSummary.BackColor = Color.FromArgb(247, 245, 245);
                    lblMatchSummary.ForeColor = Color.FromArgb(72, 62, 66);
                }
                else
                {
                    decimal diff = decimal.Round(invoiced - acceptedPayable, 2);
                    if (Math.Abs(diff) <= 0.01m)
                    {
                        lblMatchSummary.Text = line1 + Environment.NewLine + shortagePart + "3-Way Match: MATCHED";
                        lblMatchSummary.BackColor = Color.FromArgb(232, 247, 238);
                        lblMatchSummary.ForeColor = Theme.Success;
                    }
                    else
                    {
                        lblMatchSummary.Text = line1 + Environment.NewLine + shortagePart + string.Format("DISCREPANCY: Diff {0:+₱#,##0.00;-₱#,##0.00;₱0.00}", diff);
                        lblMatchSummary.BackColor = Color.FromArgb(252, 234, 232);
                        lblMatchSummary.ForeColor = Theme.Danger;
                    }
                }
                return;
            }

            if (po != null && po.Id > 0)
            {
                string line1 = string.Format("PO Total: ₱{0:N2}  (No Goods Receipt selected)", po.TotalAmount);
                if (invoiced <= 0m)
                {
                    lblMatchSummary.Text = line1 + Environment.NewLine + "Enter Invoiced Amount to preview 3-Way Match.";
                    lblMatchSummary.BackColor = Color.FromArgb(247, 245, 245);
                    lblMatchSummary.ForeColor = Color.FromArgb(72, 62, 66);
                }
                else
                {
                    decimal diff = decimal.Round(invoiced - po.TotalAmount, 2);
                    if (Math.Abs(diff) <= 0.01m)
                    {
                        lblMatchSummary.Text = line1 + Environment.NewLine + "Match Status: MATCHED with PO";
                        lblMatchSummary.BackColor = Color.FromArgb(232, 247, 238);
                        lblMatchSummary.ForeColor = Theme.Success;
                    }
                    else
                    {
                        lblMatchSummary.Text = line1 + Environment.NewLine + string.Format("DISCREPANCY vs PO: Diff {0:+₱#,##0.00;-₱#,##0.00;₱0.00}", diff);
                        lblMatchSummary.BackColor = Color.FromArgb(252, 234, 232);
                        lblMatchSummary.ForeColor = Theme.Danger;
                    }
                }
                return;
            }

            lblMatchSummary.Text = "3-Way Match: Select a Purchase Order or Goods Receipt to preview accepted payable.";
            lblMatchSummary.BackColor = Color.FromArgb(247, 245, 245);
            lblMatchSummary.ForeColor = Color.FromArgb(72, 62, 66);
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
