namespace etlc_rms.Views.Pos
{
    partial class PaymentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalDue;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblTendered;
        private System.Windows.Forms.NumericUpDown numTendered;
        private System.Windows.Forms.FlowLayoutPanel pnlQuickCash;
        private etlc_rms.Controls.RmsButton btnExact;
        private etlc_rms.Controls.RmsButton btnCash100;
        private etlc_rms.Controls.RmsButton btnCash500;
        private etlc_rms.Controls.RmsButton btnCash1000;
        private etlc_rms.Controls.RmsTextBox txtReference;
        private System.Windows.Forms.Label lblChange;
        private etlc_rms.Controls.RmsButton btnCancel;
        private etlc_rms.Controls.RmsButton btnConfirm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalDue = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblTendered = new System.Windows.Forms.Label();
            this.numTendered = new System.Windows.Forms.NumericUpDown();
            this.pnlQuickCash = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExact = new etlc_rms.Controls.RmsButton();
            this.btnCash100 = new etlc_rms.Controls.RmsButton();
            this.btnCash500 = new etlc_rms.Controls.RmsButton();
            this.btnCash1000 = new etlc_rms.Controls.RmsButton();
            this.txtReference = new etlc_rms.Controls.RmsTextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnConfirm = new etlc_rms.Controls.RmsButton();
            ((System.ComponentModel.ISupportInitialize)(this.numTendered)).BeginInit();
            this.pnlQuickCash.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(43, 33, 37);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Size = new System.Drawing.Size(392, 26);
            this.lblTitle.Text = "Payment";
            // 
            // lblTotalDue
            // 
            this.lblTotalDue.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalDue.ForeColor = System.Drawing.Color.FromArgb(123, 30, 43);
            this.lblTotalDue.Location = new System.Drawing.Point(24, 46);
            this.lblTotalDue.Size = new System.Drawing.Size(392, 42);
            this.lblTotalDue.Text = "₱0.00";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(252, 234, 232);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(24, 94);
            this.lblError.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblError.Size = new System.Drawing.Size(392, 34);
            this.lblError.Visible = false;
            // 
            // lblMethod
            // 
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(111, 99, 102);
            this.lblMethod.Location = new System.Drawing.Point(24, 134);
            this.lblMethod.Size = new System.Drawing.Size(392, 20);
            this.lblMethod.Text = "Payment Method";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.Items.AddRange(new object[] { "Cash", "Card", "EWallet" });
            this.cmbMethod.Location = new System.Drawing.Point(24, 156);
            this.cmbMethod.Size = new System.Drawing.Size(392, 25);
            this.cmbMethod.TabIndex = 1;
            this.cmbMethod.SelectedIndexChanged += new System.EventHandler(this.cmbMethod_SelectedIndexChanged);
            // 
            // lblTendered
            // 
            this.lblTendered.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTendered.ForeColor = System.Drawing.Color.FromArgb(111, 99, 102);
            this.lblTendered.Location = new System.Drawing.Point(24, 192);
            this.lblTendered.Size = new System.Drawing.Size(392, 20);
            this.lblTendered.Text = "Amount Tendered";
            // 
            // numTendered
            // 
            this.numTendered.DecimalPlaces = 2;
            this.numTendered.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.numTendered.Location = new System.Drawing.Point(24, 214);
            this.numTendered.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numTendered.Size = new System.Drawing.Size(392, 29);
            this.numTendered.TabIndex = 2;
            this.numTendered.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTendered.ValueChanged += new System.EventHandler(this.numTendered_ValueChanged);
            // 
            // pnlQuickCash
            // 
            this.pnlQuickCash.Controls.Add(this.btnExact);
            this.pnlQuickCash.Controls.Add(this.btnCash100);
            this.pnlQuickCash.Controls.Add(this.btnCash500);
            this.pnlQuickCash.Controls.Add(this.btnCash1000);
            this.pnlQuickCash.Location = new System.Drawing.Point(24, 252);
            this.pnlQuickCash.Size = new System.Drawing.Size(392, 42);
            // 
            // btnExact
            // 
            this.btnExact.CornerRadius = 6;
            this.btnExact.Size = new System.Drawing.Size(90, 34);
            this.btnExact.Text = "Exact";
            this.btnExact.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnExact.Click += new System.EventHandler(this.btnExact_Click);
            // 
            // btnCash100
            // 
            this.btnCash100.CornerRadius = 6;
            this.btnCash100.Size = new System.Drawing.Size(90, 34);
            this.btnCash100.Text = "₱100";
            this.btnCash100.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCash100.Click += new System.EventHandler(this.btnCash100_Click);
            // 
            // btnCash500
            // 
            this.btnCash500.CornerRadius = 6;
            this.btnCash500.Size = new System.Drawing.Size(90, 34);
            this.btnCash500.Text = "₱500";
            this.btnCash500.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCash500.Click += new System.EventHandler(this.btnCash500_Click);
            // 
            // btnCash1000
            // 
            this.btnCash1000.CornerRadius = 6;
            this.btnCash1000.Size = new System.Drawing.Size(90, 34);
            this.btnCash1000.Text = "₱1,000";
            this.btnCash1000.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCash1000.Click += new System.EventHandler(this.btnCash1000_Click);
            // 
            // txtReference
            // 
            this.txtReference.LabelText = "Reference Number (Card / E-Wallet)";
            this.txtReference.Location = new System.Drawing.Point(24, 252);
            this.txtReference.MaxLength = 128;
            this.txtReference.Size = new System.Drawing.Size(392, 78);
            this.txtReference.Visible = false;
            // 
            // lblChange
            // 
            this.lblChange.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(30, 123, 74);
            this.lblChange.Location = new System.Drawing.Point(24, 340);
            this.lblChange.Size = new System.Drawing.Size(392, 30);
            this.lblChange.Text = "Change: ₱0.00";
            // 
            // btnCancel
            // 
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(164, 384);
            this.btnCancel.Size = new System.Drawing.Size(116, 42);
            this.btnCancel.Text = "Cancel (Esc)";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.CornerRadius = 8;
            this.btnConfirm.Location = new System.Drawing.Point(288, 384);
            this.btnConfirm.Size = new System.Drawing.Size(128, 42);
            this.btnConfirm.Text = "Complete Sale";
            this.btnConfirm.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // PaymentDialog
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 446);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.pnlQuickCash);
            this.Controls.Add(this.numTendered);
            this.Controls.Add(this.lblTendered);
            this.Controls.Add(this.cmbMethod);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblTotalDue);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            ((System.ComponentModel.ISupportInitialize)(this.numTendered)).EndInit();
            this.pnlQuickCash.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
