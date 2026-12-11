using System;
using System.Collections.Generic;
using System.Windows.Forms;
using etlc_rms.contracts.Pos;

namespace etlc_rms.Views.Pos
{
    public partial class PaymentDialog : Form
    {
        private decimal _totalDue;

        public List<CheckoutPaymentRequest> Payments { get; private set; }

        public PaymentDialog()
        {
            InitializeComponent();
            Payments = new List<CheckoutPaymentRequest>();
            cmbMethod.SelectedIndex = 0;
        }

        public void Initialize(decimal totalDue)
        {
            _totalDue = decimal.Round(totalDue, 2);
            lblTotalDue.Text = "₱" + _totalDue.ToString("N2");
            numTendered.Value = _totalDue;
            UpdateChange();
            UpdateMethodFields();
        }

        private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMethodFields();
        }

        private void UpdateMethodFields()
        {
            bool isCash = cmbMethod.SelectedIndex == 0;
            txtReference.Visible = !isCash;
            pnlQuickCash.Visible = isCash;
            if (!isCash)
            {
                numTendered.Value = _totalDue;
            }
            UpdateChange();
        }

        private void numTendered_ValueChanged(object sender, EventArgs e)
        {
            UpdateChange();
        }

        private void UpdateChange()
        {
            decimal change = numTendered.Value - _totalDue;
            lblChange.Text = change >= 0 ? "Change: ₱" + change.ToString("N2") : "Short by: ₱" + Math.Abs(change).ToString("N2");
        }

        private void btnExact_Click(object sender, EventArgs e) { numTendered.Value = _totalDue; }
        private void btnCash100_Click(object sender, EventArgs e) { numTendered.Value = 100m; }
        private void btnCash500_Click(object sender, EventArgs e) { numTendered.Value = 500m; }
        private void btnCash1000_Click(object sender, EventArgs e) { numTendered.Value = 1000m; }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            string method = cmbMethod.SelectedItem != null ? cmbMethod.SelectedItem.ToString() : "Cash";

            if (numTendered.Value < _totalDue)
            {
                lblError.Text = "Amount tendered is less than total due.";
                lblError.Visible = true;
                return;
            }

            if (method != "Cash" && string.IsNullOrWhiteSpace(txtReference.InputText))
            {
                txtReference.ErrorMessage = "Reference number is required for " + method + ".";
                return;
            }

            Payments = new List<CheckoutPaymentRequest>
            {
                new CheckoutPaymentRequest
                {
                    PaymentMethod = method,
                    Amount = numTendered.Value,
                    ReferenceNumber = method == "Cash" ? null : txtReference.InputText.Trim()
                }
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
