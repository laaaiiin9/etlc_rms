namespace etlc_rms.Views.Purchasing
{
    partial class SupplierEditorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblError;
        private etlc_rms.Controls.RmsTextBox txtName;
        private etlc_rms.Controls.RmsTextBox txtContact;
        private etlc_rms.Controls.RmsTextBox txtPhone;
        private etlc_rms.Controls.RmsTextBox txtEmail;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.NumericUpDown numTerms;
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
            this.txtName = new etlc_rms.Controls.RmsTextBox();
            this.txtContact = new etlc_rms.Controls.RmsTextBox();
            this.txtPhone = new etlc_rms.Controls.RmsTextBox();
            this.txtEmail = new etlc_rms.Controls.RmsTextBox();
            this.lblTerms = new System.Windows.Forms.Label();
            this.numTerms = new System.Windows.Forms.NumericUpDown();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            ((System.ComponentModel.ISupportInitialize)(this.numTerms)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(432, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add Supplier";
            // lblError
            this.lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(24, 52);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(432, 34);
            this.lblError.TabIndex = 1;
            this.lblError.Visible = false;
            // txtName
            this.txtName.LabelText = "Supplier Name";
            this.txtName.Location = new System.Drawing.Point(24, 92);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(432, 78);
            this.txtName.TabIndex = 2;
            // txtContact
            this.txtContact.LabelText = "Contact Person";
            this.txtContact.Location = new System.Drawing.Point(24, 174);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(432, 78);
            this.txtContact.TabIndex = 3;
            // txtPhone
            this.txtPhone.DigitsOnly = true;
            this.txtPhone.LabelText = "Phone";
            this.txtPhone.Location = new System.Drawing.Point(24, 256);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PrefixText = "+63";
            this.txtPhone.Size = new System.Drawing.Size(210, 78);
            this.txtPhone.TabIndex = 4;
            // txtEmail
            this.txtEmail.LabelText = "Email";
            this.txtEmail.Location = new System.Drawing.Point(246, 256);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(210, 78);
            this.txtEmail.TabIndex = 5;
            // lblTerms
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblTerms.Location = new System.Drawing.Point(24, 340);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(180, 20);
            this.lblTerms.TabIndex = 6;
            this.lblTerms.Text = "Payment Terms (Days)";
            // numTerms
            this.numTerms.Location = new System.Drawing.Point(24, 362);
            this.numTerms.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numTerms.Name = "numTerms";
            this.numTerms.Size = new System.Drawing.Size(140, 25);
            this.numTerms.TabIndex = 7;
            this.numTerms.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // btnCancel
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(212, 408);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // btnSave
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(336, 408);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // loadingOverlay
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(480, 468);
            this.loadingOverlay.TabIndex = 10;
            this.loadingOverlay.Visible = false;
            // SupplierEditorDialog
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 468);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.numTerms);
            this.Controls.Add(this.lblTerms);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.txtName);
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
