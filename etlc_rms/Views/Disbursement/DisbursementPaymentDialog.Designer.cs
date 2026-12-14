namespace etlc_rms.Views.Disbursement
{
    partial class DisbursementPaymentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private etlc_rms.Controls.RmsTextBox txtReference;
        private etlc_rms.Controls.RmsTextBox txtNotes;
        private etlc_rms.Controls.RmsButton btnCancel;
        private etlc_rms.Controls.RmsButton btnSave;
        private etlc_rms.Controls.LoadingOverlay loadingOverlay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.txtReference = new etlc_rms.Controls.RmsTextBox();
            this.txtNotes = new etlc_rms.Controls.RmsTextBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(412, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Pay Supplier Invoice";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(30)))), ((int)(((byte)(43)))));
            this.lblSubtitle.Location = new System.Drawing.Point(24, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(412, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Remaining Balance: ₱0.00";
            this.lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(24, 72);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(412, 32);
            this.lblError.TabIndex = 2;
            this.lblError.Visible = false;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblAmount.Location = new System.Drawing.Point(24, 110);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(196, 20);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "Payment Amount";
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAmount.Location = new System.Drawing.Point(24, 132);
            this.numAmount.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(196, 25);
            this.numAmount.TabIndex = 4;
            this.numAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblMethod.Location = new System.Drawing.Point(236, 110);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(200, 20);
            this.lblMethod.TabIndex = 5;
            this.lblMethod.Text = "Payment Method";
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMethod.Items.AddRange(new object[] {
            "BankTransfer",
            "Check",
            "Cash",
            "EWallet",
            "Card"});
            this.cmbMethod.Location = new System.Drawing.Point(236, 132);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(200, 25);
            this.cmbMethod.TabIndex = 6;
            this.txtReference.LabelText = "Reference / Check #";
            this.txtReference.Location = new System.Drawing.Point(24, 168);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(412, 78);
            this.txtReference.TabIndex = 7;
            this.txtNotes.LabelText = "Notes (optional)";
            this.txtNotes.Location = new System.Drawing.Point(24, 250);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(412, 78);
            this.txtNotes.TabIndex = 8;
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(192, 342);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(316, 342);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Post Payment";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(460, 402);
            this.loadingOverlay.TabIndex = 11;
            this.loadingOverlay.Visible = false;
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 402);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.cmbMethod);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.numAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DisbursementPaymentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pay Supplier Invoice";
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
