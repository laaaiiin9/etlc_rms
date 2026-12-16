using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.Controls;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Pos
{
    public partial class PosView
    {
        private RmsButton _btnInstallment;

        private void EnsureInstallmentButton()
        {
            if (_btnInstallment != null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (btnHold == null || btnHold.Parent == null) return;

            _btnInstallment = new RmsButton
            {
                Text = "Installment",
                Variant = RmsButtonVariant.Secondary,
                Size = new Size(120, btnHold.Height),
                Dock = DockStyle.Right
            };
            _btnInstallment.Click += async (s, e) => await StartInstallmentCheckoutAsync();

            var parent = btnHold.Parent;
            parent.Controls.Add(_btnInstallment);
            _btnInstallment.BringToFront();
        }

        private async Task StartInstallmentCheckoutAsync()
        {
            if (_cart == null || _cart.Count == 0)
            {
                Notify("Add at least one product to the cart first.", ToastTone.Warning);
                return;
            }

            var cust = cmbCustomer.SelectedItem as CustomerDto;
            if (cust == null || cust.Id <= 0)
            {
                Notify("Please select a registered customer for a Monthly Installment order.", ToastTone.Warning);
                cmbCustomer.Focus();
                return;
            }

            decimal totalAmount = _cart.Sum(i => i.UnitPrice * i.Quantity);
            string itemsDesc = string.Join(", ", _cart.Select(i => i.Quantity > 1 ? (i.Quantity.ToString("0") + "x " + i.ProductName) : i.ProductName));

            using (var dlg = new Form
            {
                Text = "Monthly Installment Checkout",
                Size = new Size(500, 470),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Theme.Surface
            })
            {
                var lblCust = new Label { Text = "Customer: " + cust.FullName, Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = Theme.Primary, Location = new Point(24, 18), AutoSize = true };
                var lblItems = new Label { Text = "Items: " + itemsDesc, Font = new Font("Segoe UI", 9.5f), ForeColor = Theme.TextMuted, Location = new Point(24, 44), Size = new Size(440, 22), AutoEllipsis = true };
                var lblTotal = new Label { Text = "Total Price: PHP " + totalAmount.ToString("N2"), Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), ForeColor = Theme.Text, Location = new Point(24, 72), AutoSize = true };

                var numDown = new NumericUpDown { Location = new Point(190, 108), Width = 150, Maximum = totalAmount > 1 ? totalAmount - 1 : 0, DecimalPlaces = 2, Value = Math.Round(totalAmount * 0.20m, 2) };
                var numMonths = new NumericUpDown { Location = new Point(190, 144), Width = 100, Minimum = 1, Maximum = 60, Value = 12 };
                var numRate = new NumericUpDown { Location = new Point(190, 180), Width = 100, Minimum = 0, Maximum = 100, DecimalPlaces = 2, Value = 10 };
                var numWarranty = new NumericUpDown { Location = new Point(190, 216), Width = 100, Minimum = 1, Maximum = 120, Value = 12 };
                var txtSerial = new TextBox { Location = new Point(190, 252), Width = 270, Text = "ETLC-" + DateTime.Now.ToString("yyyyMMddHHmm") };

                var lblPreview = new Label
                {
                    Location = new Point(24, 294),
                    Size = new Size(436, 72),
                    BackColor = Theme.PrimaryTint,
                    ForeColor = Theme.Text,
                    Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                    Padding = new Padding(10),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                Action updatePreview = () =>
                {
                    decimal principal = Math.Max(0m, totalAmount - numDown.Value);
                    decimal interest = Math.Round(principal * (numRate.Value / 100m), 2);
                    decimal financed = principal + interest;
                    decimal monthly = Math.Round(financed / numMonths.Value, 2);
                    lblPreview.Text = string.Format(
                        "Financed: PHP {0:N2}  (Interest: PHP {1:N2})\r\nMonthly Amortization ({2} mos): PHP {3:N2} / month",
                        financed, interest, (int)numMonths.Value, monthly);
                };

                numDown.ValueChanged += (s, e) => updatePreview();
                numMonths.ValueChanged += (s, e) => updatePreview();
                numRate.ValueChanged += (s, e) => updatePreview();
                updatePreview();

                var btnConfirm = new RmsButton { Text = "Confirm Installment", Variant = RmsButtonVariant.Primary, Size = new Size(175, 36), Location = new Point(285, 380), DialogResult = DialogResult.OK };
                var btnCancel = new RmsButton { Text = "Cancel", Variant = RmsButtonVariant.Secondary, Size = new Size(95, 36), Location = new Point(182, 380), DialogResult = DialogResult.Cancel };

                dlg.Controls.AddRange(new Control[]
                {
                    lblCust, lblItems, lblTotal,
                    new Label { Text = "Down Payment (PHP):", Location = new Point(24, 112), AutoSize = true }, numDown,
                    new Label { Text = "Duration (1–60 Months):", Location = new Point(24, 148), AutoSize = true }, numMonths,
                    new Label { Text = "Interest Rate (%):", Location = new Point(24, 184), AutoSize = true }, numRate,
                    new Label { Text = "Warranty (Months):", Location = new Point(24, 220), AutoSize = true }, numWarranty,
                    new Label { Text = "Unit Serial #:", Location = new Point(24, 256), AutoSize = true }, txtSerial,
                    lblPreview, btnCancel, btnConfirm
                });
                dlg.AcceptButton = btnConfirm;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    loadingOverlay.ShowLoading("Creating installment plan and warranty...");
                    try
                    {
                        var plan = await _crmService.CreateInstallmentPlanAsync(new CreateInstallmentPlanRequest
                        {
                            CustomerId = cust.Id,
                            ProductDescription = itemsDesc,
                            TotalAmount = totalAmount,
                            DownPayment = numDown.Value,
                            InterestRatePercent = numRate.Value,
                            TermMonths = (int)numMonths.Value,
                            StartDateUtc = DateTime.UtcNow,
                            Notes = "Created from POS Monthly Installment checkout"
                        });

                        string baseSerial = string.IsNullOrWhiteSpace(txtSerial.Text) ? ("ETLC-" + DateTime.Now.ToString("yyyyMMddHHmm")) : txtSerial.Text.Trim();
                        int idx = 1;
                        foreach (var item in _cart)
                        {
                            string sn = _cart.Count > 1 ? (baseSerial + "-" + idx) : baseSerial;
                            await _crmService.CreateWarrantyAsync(new CreateWarrantyRecordRequest
                            {
                                CustomerId = cust.Id,
                                ProductId = item.ProductId,
                                SerialNumber = sn,
                                PurchaseDateUtc = DateTime.UtcNow,
                                WarrantyMonths = (int)numWarranty.Value
                            });
                            idx++;
                        }

                        _cart.Clear();
                        _pendingIdempotencyKey = null;
                        RefreshCartGrid();

                        Notify(string.Format("Installment {0} & Warranty created! Monthly: PHP {1:N2} ({2} mos). Visible in Warranties & Installments.",
                            plan.PlanNumber, plan.MonthlyAmortization, plan.TermMonths), ToastTone.Success);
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
            }
        }
    }
}
