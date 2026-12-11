namespace etlc_rms.Views.Purchasing
{
    partial class SupplierEditorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblError;
        private etlc_rms.Controls.RmsTextBox txtCode;
        private etlc_rms.Controls.RmsTextBox txtName;
        private etlc_rms.Controls.RmsTextBox txtContact;
        private etlc_rms.Controls.RmsTextBox txtPhone;
        private etlc_rms.Controls.RmsTextBox txtEmail;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.NumericUpDown numTerms;
        private System.Windows.Forms.CheckBox chkActive;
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
            this.lblError = new System.Windows.Forms.Label();
            this.txtCode = new etlc_rms.Controls.RmsTextBox();
            this.txtName = new etlc_rms.Controls.RmsTextBox();
            this.txtContact = new etlc_rms.Controls.RmsTextBox();
            this.txtPhone = new etlc_rms.Controls.RmsTextBox();
            this.txtEmail = new etlc_rms.Controls.RmsTextBox();
            this.lblTerms = new System.Windows.Forms.Label();
            this.numTerms = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            ((System.ComponentModel.ISupportInitialize)(this.numTerms)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(43, 33, 37);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Size = new System.Drawing.Size(432, 30);
            this.lblTitle.Text = "Add Supplier";
            this.lblError.BackColor = System.Drawing.Color.FromArgb(252, 234, 232);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(24, 52);
            this.lblError.Size = new System.Drawing.Size(432, 34);
            this.lblError.Visible = false;
            this.txtCode.LabelText = "Supplier Code";
            this.txtCode.Location = new System.Drawing.Point(24, 92);
            this.txtCode.Size = new System.Drawing.Size(160, 78);
            this.txtName.LabelText = "Supplier Name";
            this.txtName.Location = new System.Drawing.Point(196, 92);
            this.txtName.Size = new System.Drawing.Size(260, 78);
            this.txtContact.LabelText = "Contact Person";
            this.txtContact.Location = new System.Drawing.Point(24, 174);
            this.txtContact.Size = new System.Drawing.Size(432, 78);
            this.txtPhone.LabelText = "Phone";
            this.txtPhone.Location = new System.Drawing.Point(24, 256);
            this.txtPhone.Size = new System.Drawing.Size(210, 78);
            this.txtEmail.LabelText = "Email";
            this.txtEmail.Location = new System.Drawing.Point(246, 256);
            this.txtEmail.Size = new System.Drawing.Size(210, 78);
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(111, 99, 102);
            this.lblTerms.Location = new System.Drawing.Point(24, 340);
            this.lblTerms.Size = new System.Drawing.Size(180, 20);
            this.lblTerms.Text = "Payment Terms (Days)";
            this.numTerms.Location = new System.Drawing.Point(24, 362);
            this.numTerms.Maximum = 365;
            this.numTerms.Size = new System.Drawing.Size(120, 25);
            this.numTerms.Value = 30;
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.Location = new System.Drawing.Point(180, 364);
            this.chkActive.Text = "Active";
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(212, 412);
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(336, 412);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Save";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Visible = false;
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 472);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.numTerms);
            this.Controls.Add(this.lblTerms);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SupplierEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Supplier";
            ((System.ComponentModel.ISupportInitialize)(this.numTerms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
