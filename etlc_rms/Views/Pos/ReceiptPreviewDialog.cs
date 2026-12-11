using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using etlc_rms.contracts.Pos;

namespace etlc_rms.Views.Pos
{
    public partial class ReceiptPreviewDialog : Form
    {
        private string _receiptText = string.Empty;

        public ReceiptPreviewDialog()
        {
            InitializeComponent();
        }

        public void Initialize(SaleDto sale)
        {
            if (sale == null) return;

            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine(CenterText(sale.StoreName ?? "ETLC Retail Store", 40));
            if (!sale.IsTaxAuthorityRegistered)
            {
                sb.AppendLine(CenterText("THIS IS NOT AN OFFICIAL RECEIPT", 40));
            }
            sb.AppendLine("========================================");
            sb.AppendLine("Receipt #: " + sale.ReceiptNumber);
            sb.AppendLine("Date:      " + sale.SaleDateUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Cashier:   " + sale.CashierName);
            sb.AppendLine("Customer:  " + sale.CustomerName);
            sb.AppendLine("----------------------------------------");
            foreach (var line in sale.Lines)
            {
                sb.AppendLine(line.ProductName);
                sb.AppendLine(string.Format("  {0:0.###} x {1,10:N2} = {2,12:N2}", line.Quantity, line.UnitPrice, line.LineTotal));
            }
            sb.AppendLine("----------------------------------------");
            sb.AppendLine(string.Format("Subtotal:                {0,15:N2}", sale.Subtotal));
            if (sale.DiscountAmount > 0)
            {
                sb.AppendLine(string.Format("Promotion Discount:     -{0,15:N2}", sale.DiscountAmount));
            }
            if (sale.LoyaltyDiscountAmount > 0)
            {
                sb.AppendLine(string.Format("Loyalty Discount:       -{0,15:N2}", sale.LoyaltyDiscountAmount));
            }
            sb.AppendLine(string.Format("VAT ({0:0.##}% {1}):       {2,15:N2}", sale.TaxRate, sale.IsTaxInclusive ? "Incl" : "Excl", sale.TaxAmount));
            sb.AppendLine(string.Format("TOTAL:                   {0,15:N2}", sale.TotalAmount));
            sb.AppendLine("----------------------------------------");
            foreach (var pay in sale.Payments)
            {
                string label = pay.PaymentMethod + (string.IsNullOrEmpty(pay.ReferenceNumber) ? "" : " (" + pay.ReferenceNumber + ")");
                sb.AppendLine(string.Format("{0,-24} {1,15:N2}", label, pay.Amount));
            }
            sb.AppendLine(string.Format("Change:                  {0,15:N2}", sale.ChangeAmount));
            if (sale.LoyaltyPointsEarned > 0)
            {
                sb.AppendLine(string.Format("Points Earned:           {0,15:N2}", sale.LoyaltyPointsEarned));
            }
            sb.AppendLine("========================================");
            sb.AppendLine(CenterText(sale.ReceiptFooterText ?? "Thank you!", 40));

            _receiptText = sb.ToString();
            txtReceipt.Text = _receiptText;
        }

        private static string CenterText(string text, int width)
        {
            if (string.IsNullOrEmpty(text) || text.Length >= width) return text ?? string.Empty;
            int pad = (width - text.Length) / 2;
            return new string(' ', pad) + text;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (var doc = new PrintDocument())
            using (var dlg = new PrintDialog())
            {
                doc.PrintPage += (s, ev) =>
                {
                    using (var font = new Font("Consolas", 9F))
                    {
                        ev.Graphics.DrawString(_receiptText, font, Brushes.Black, 10, 10);
                    }
                };
                dlg.Document = doc;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    doc.Print();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
