namespace etlc_rms.Views.Crm
{
    partial class CustomerEditorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblError;
        private etlc_rms.Controls.RmsTextBox txtFirstName;
        private etlc_rms.Controls.RmsTextBox txtLastName;
        private etlc_rms.Controls.RmsTextBox txtPhone;
        private etlc_rms.Controls.RmsTextBox txtEmail;
        private etlc_rms.Controls.RmsTextBox txtAddress;
        private System.Windows.Forms.CheckBox chkConsent;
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
            this.txtFirstName = new etlc_rms.Controls.RmsTextBox();
            this.txtLastName = new etlc_rms.Controls.RmsTextBox();
            this.txtPhone = new etlc_rms.Controls.RmsTextBox();
            this.txtEmail = new etlc_rms.Controls.RmsTextBox();
            this.txtAddress = new etlc_rms.Controls.RmsTextBox();
            this.chkConsent = new System.Windows.Forms.CheckBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(43, 33, 37);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Size = new System.Drawing.Size(432, 30);
            this.lblTitle.Text = "Register Customer";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(252, 234, 232);
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(24, 52);
            this.lblError.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblError.Size = new System.Drawing.Size(432, 34);
            this.lblError.Visible = false;
            // 
            // txtFirstName
            // 
            this.txtFirstName.LabelText = "First Name";
            this.txtFirstName.Location = new System.Drawing.Point(24, 92);
            this.txtFirstName.MaxLength = 100;
            this.txtFirstName.Size = new System.Drawing.Size(210, 78);
            this.txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            this.txtLastName.LabelText = "Last Name";
            this.txtLastName.Location = new System.Drawing.Point(246, 92);
            this.txtLastName.MaxLength = 100;
            this.txtLastName.Size = new System.Drawing.Size(210, 78);
            this.txtLastName.TabIndex = 2;
            // 
            // txtPhone
            // 
            this.txtPhone.DigitsOnly = true;
            this.txtPhone.LabelText = "Phone";
            this.txtPhone.Location = new System.Drawing.Point(24, 174);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.PrefixText = "+63";
            this.txtPhone.Size = new System.Drawing.Size(210, 78);
            this.txtPhone.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.LabelText = "Email";
            this.txtEmail.Location = new System.Drawing.Point(246, 174);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Size = new System.Drawing.Size(210, 78);
            this.txtEmail.TabIndex = 4;
            // 
            // txtAddress
            // 
            this.txtAddress.LabelText = "Address (optional)";
            this.txtAddress.Location = new System.Drawing.Point(24, 256);
            this.txtAddress.MaxLength = 300;
            this.txtAddress.Size = new System.Drawing.Size(432, 78);
            this.txtAddress.TabIndex = 5;
            // 
            // chkConsent
            // 
            this.chkConsent.AutoSize = true;
            this.chkConsent.Checked = true;
            this.chkConsent.Location = new System.Drawing.Point(24, 342);
            this.chkConsent.Text = "Customer consents to storing contact details";
            this.chkConsent.TabIndex = 6;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.Location = new System.Drawing.Point(24, 372);
            this.chkActive.Text = "Active";
            this.chkActive.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(212, 412);
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(336, 412);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Save";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Visible = false;
            // 
            // CustomerEditorDialog
            // 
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
            this.Controls.Add(this.chkConsent);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Register Customer";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
