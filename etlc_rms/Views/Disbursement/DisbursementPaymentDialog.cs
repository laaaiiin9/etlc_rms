using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Disbursement;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Disbursement
{
    public partial class DisbursementPaymentDialog : Form
    {
        private DisbursementApiService _service;
        private SupplierInvoiceDto _invoice;

        public DisbursementPaymentDialog()
        {
            InitializeComponent();
            cmbMethod.SelectedIndex = 0;
        }

        public void Initialize(DisbursementApiService service, SupplierInvoiceDto invoice)
        {
            _service = service;
            _invoice = invoice;

            lblTitle.Text = "Pay Invoice " + invoice.InvoiceNumber;
            lblSubtitle.Text = string.Format("{0}  |  Remaining Balance: ₱{1:N2}", invoice.SupplierName, invoice.BalanceAmount);
            numAmount.Maximum = invoice.BalanceAmount > 0 ? invoice.BalanceAmount : 1m;
            numAmount.Value = invoice.BalanceAmount > 0 ? invoice.BalanceAmount : 0m;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_service == null || _invoice == null) return;
            lblError.Visible = false;

            if (numAmount.Value <= 0)
            {
                lblError.Text = "Payment amount must be greater than zero.";
                lblError.Visible = true;
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Posting payment...");
            try
            {
                await _service.CreatePaymentAsync(new CreateDisbursementRequest
                {
                    SupplierInvoiceId = _invoice.Id,
                    PaymentDateUtc = DateTime.UtcNow,
                    Amount = numAmount.Value,
                    PaymentMethod = cmbMethod.SelectedItem != null ? cmbMethod.SelectedItem.ToString() : "BankTransfer",
                    ReferenceNumber = txtReference.InputText.Trim(),
                    Notes = txtNotes.InputText.Trim()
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
