namespace etlc_rms.Views.Pos
{
    partial class ReceiptPreviewDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtReceipt;
        private etlc_rms.Controls.RmsButton btnPrint;
        private etlc_rms.Controls.RmsButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.btnPrint = new etlc_rms.Controls.RmsButton();
            this.btnClose = new etlc_rms.Controls.RmsButton();
            this.SuspendLayout();
            // 
            // txtReceipt
            // 
            this.txtReceipt.BackColor = System.Drawing.Color.White;
            this.txtReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceipt.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtReceipt.Location = new System.Drawing.Point(20, 20);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(360, 420);
            this.txtReceipt.TabIndex = 0;
            // 
            // btnPrint
            // 
            this.btnPrint.CornerRadius = 8;
            this.btnPrint.Location = new System.Drawing.Point(144, 456);
            this.btnPrint.Size = new System.Drawing.Size(112, 38);
            this.btnPrint.Text = "Print";
            this.btnPrint.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnClose
            // 
            this.btnClose.CornerRadius = 8;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.Location = new System.Drawing.Point(264, 456);
            this.btnClose.Size = new System.Drawing.Size(116, 38);
            this.btnClose.Text = "Done";
            this.btnClose.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ReceiptPreviewDialog
            // 
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 245);
            this.ClientSize = new System.Drawing.Size(400, 514);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.txtReceipt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReceiptPreviewDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receipt Preview";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
