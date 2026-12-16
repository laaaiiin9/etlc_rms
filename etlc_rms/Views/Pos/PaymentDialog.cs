using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Pos;

namespace etlc_rms.Views.Pos
{
    public partial class PaymentDialog : Form
    {
        private decimal _totalDue;
        private int _defaultHeight;

        private Panel _pnlInstallment;
        private NumericUpDown _numDownPayment;
        private NumericUpDown _numMonths;
        private NumericUpDown _numInterest;
        private NumericUpDown _numWarranty;
        private TextBox _txtSerial;
        private Label _lblInstallmentPreview;

        public List<CheckoutPaymentRequest> Payments { get; private set; }
        public bool IsInstallment { get; private set; }
        public decimal DownPayment { get; private set; }
        public int TermMonths { get; private set; }
        public decimal InterestRatePercent { get; private set; }
        public int WarrantyMonths { get; private set; }
        public string SerialNumber { get; private set; }

        public PaymentDialog()
        {
            InitializeComponent();
            _defaultHeight = Height;
            Payments = new List<CheckoutPaymentRequest>();

            if (!cmbMethod.Items.Contains("Monthly Installment"))
            {
                cmbMethod.Items.Add("Monthly Installment");
            }
            BuildInstallmentPanel();
            cmbMethod.SelectedIndex = 0;
        }

        private void BuildInstallmentPanel()
        {
            _pnlInstallment = new Panel
            {
                Visible = false,
                BackColor = Theme.Surface,
                Location = new Point(24, 155),
                Size = new Size(ClientSize.Width - 48, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _numDownPayment = new NumericUpDown { Location = new Point(165, 6), Width = 140, DecimalPlaces = 2, Maximum = 10000000m };
            _numMonths = new NumericUpDown { Location = new Point(165, 38), Width = 90, Minimum = 1, Maximum = 60, Value = 12 };
            _numInterest = new NumericUpDown { Location = new Point(165, 70), Width = 90, DecimalPlaces = 2, Minimum = 0, Maximum = 100, Value = 10 };
            _numWarranty = new NumericUpDown { Location = new Point(165, 102), Width = 90, Minimum = 1, Maximum = 120, Value = 12 };
            _txtSerial = new TextBox { Location = new Point(165, 134), Width = 210, Text = "ETLC-" + DateTime.Now.ToString("yyyyMMddHHmm") };

            _lblInstallmentPreview = new Label
            {
                Location = new Point(0, 170),
                Size = new Size(_pnlInstallment.Width, 68),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Theme.PrimaryTint,
                ForeColor = Theme.Text,
                Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _numDownPayment.ValueChanged += (s, e) => UpdateInstallmentPreview();
            _numMonths.ValueChanged += (s, e) => UpdateInstallmentPreview();
            _numInterest.ValueChanged += (s, e) => UpdateInstallmentPreview();

            _pnlInstallment.Controls.AddRange(new Control[]
            {
                new Label { Text = "Down Payment (PHP):", Location = new Point(0, 10), AutoSize = true }, _numDownPayment,
                new Label { Text = "Duration (1–60 mos):", Location = new Point(0, 42), AutoSize = true }, _numMonths,
                new Label { Text = "Interest Rate (%):", Location = new Point(0, 74), AutoSize = true }, _numInterest,
                new Label { Text = "Warranty (Months):", Location = new Point(0, 106), AutoSize = true }, _numWarranty,
                new Label { Text = "Unit Serial #:", Location = new Point(0, 138), AutoSize = true }, _txtSerial,
                _lblInstallmentPreview
            });

            Controls.Add(_pnlInstallment);
            _pnlInstallment.BringToFront();
        }

        public void Initialize(decimal totalDue)
        {
            _totalDue = decimal.Round(totalDue, 2);
            lblTotalDue.Text = "₱" + _totalDue.ToString("N2");
            numTendered.Value = _totalDue;

            _numDownPayment.Maximum = _totalDue > 1m ? _totalDue - 1m : 0m;
            _numDownPayment.Value = Math.Min(_numDownPayment.Maximum, Math.Round(_totalDue * 0.20m, 2));

            UpdateChange();
            UpdateMethodFields();
            UpdateInstallmentPreview();
        }

        private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMethodFields();
        }

        private void UpdateMethodFields()
        {
            string method = cmbMethod.SelectedItem != null ? cmbMethod.SelectedItem.ToString() : "Cash";
            bool isInstallment = string.Equals(method, "Monthly Installment", StringComparison.OrdinalIgnoreCase);
            bool isCash = string.Equals(method, "Cash", StringComparison.OrdinalIgnoreCase);

            _pnlInstallment.Visible = isInstallment;
            txtReference.Visible = !isCash && !isInstallment;
            pnlQuickCash.Visible = isCash;
            numTendered.Visible = !isInstallment;
            lblChange.Visible = !isInstallment;

            if (isInstallment)
            {
                Height = Math.Max(_defaultHeight, 520);
                UpdateInstallmentPreview();
            }
            else
            {
                Height = _defaultHeight;
                if (!isCash)
                {
                    numTendered.Value = _totalDue;
                }
                UpdateChange();
            }
        }

        private void UpdateInstallmentPreview()
        {
            if (_lblInstallmentPreview == null) return;
            decimal principal = Math.Max(0m, _totalDue - _numDownPayment.Value);
            decimal interest = Math.Round(principal * (_numInterest.Value / 100m), 2);
            decimal financed = principal + interest;
            decimal monthly = Math.Round(financed / _numMonths.Value, 2);

            _lblInstallmentPreview.Text = string.Format(
                "Down Payment: ₱{0:N2}  |  Interest: ₱{1:N2}\r\nMonthly ({2} mos): ₱{3:N2} / mo  (Total Financed: ₱{4:N2})",
                _numDownPayment.Value, interest, (int)_numMonths.Value, monthly, financed);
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

            if (string.Equals(method, "Monthly Installment", StringComparison.OrdinalIgnoreCase))
            {
                IsInstallment = true;
                DownPayment = _numDownPayment.Value;
                TermMonths = (int)_numMonths.Value;
                InterestRatePercent = _numInterest.Value;
                WarrantyMonths = (int)_numWarranty.Value;
                SerialNumber = string.IsNullOrWhiteSpace(_txtSerial.Text)
                    ? ("ETLC-" + DateTime.Now.ToString("yyyyMMddHHmm"))
                    : _txtSerial.Text.Trim();

                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            IsInstallment = false;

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
