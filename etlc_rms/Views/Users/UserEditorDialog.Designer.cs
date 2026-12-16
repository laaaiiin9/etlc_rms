namespace etlc_rms.Views.Users
{
    partial class UserEditorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblError;
        private etlc_rms.Controls.RmsTextBox txtUsername;
        private etlc_rms.Controls.RmsTextBox txtFullName;
        private etlc_rms.Controls.RmsTextBox txtEmail;
        private etlc_rms.Controls.RmsTextBox txtPhone;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private etlc_rms.Controls.RmsTextBox txtPassword;
        private etlc_rms.Controls.RmsButton btnCancel;
        private etlc_rms.Controls.RmsButton btnSave;
        private etlc_rms.Controls.LoadingOverlay loadingOverlay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtUsername = new etlc_rms.Controls.RmsTextBox();
            this.txtFullName = new etlc_rms.Controls.RmsTextBox();
            this.txtEmail = new etlc_rms.Controls.RmsTextBox();
            this.txtPhone = new etlc_rms.Controls.RmsTextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.txtPassword = new etlc_rms.Controls.RmsTextBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(412, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add Employee";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(24, 52);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblError.Size = new System.Drawing.Size(412, 34);
            this.lblError.TabIndex = 1;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
            this.txtUsername.ErrorMessage = "";
            this.txtUsername.InputText = "";
            this.txtUsername.IsPassword = false;
            this.txtUsername.LabelText = "Username";
            this.txtUsername.Location = new System.Drawing.Point(24, 92);
            this.txtUsername.MaxLength = 64;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = false;
            this.txtUsername.Size = new System.Drawing.Size(412, 78);
            this.txtUsername.TabIndex = 2;
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.Transparent;
            this.txtFullName.ErrorMessage = "";
            this.txtFullName.InputText = "";
            this.txtFullName.IsPassword = false;
            this.txtFullName.LabelText = "Full Name";
            this.txtFullName.Location = new System.Drawing.Point(24, 174);
            this.txtFullName.MaxLength = 150;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.ReadOnly = false;
            this.txtFullName.Size = new System.Drawing.Size(412, 78);
            this.txtFullName.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.Transparent;
            this.txtEmail.ErrorMessage = "";
            this.txtEmail.InputText = "";
            this.txtEmail.IsPassword = false;
            this.txtEmail.LabelText = "Email (optional)";
            this.txtEmail.Location = new System.Drawing.Point(24, 256);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = false;
            this.txtEmail.Size = new System.Drawing.Size(200, 78);
            this.txtEmail.TabIndex = 4;
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.Transparent;
            this.txtPhone.DigitsOnly = true;
            this.txtPhone.ErrorMessage = "";
            this.txtPhone.InputText = "";
            this.txtPhone.IsPassword = false;
            this.txtPhone.LabelText = "Phone (optional)";
            this.txtPhone.Location = new System.Drawing.Point(236, 256);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PrefixText = "+63";
            this.txtPhone.ReadOnly = false;
            this.txtPhone.Size = new System.Drawing.Size(200, 78);
            this.txtPhone.TabIndex = 5;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblRole.Location = new System.Drawing.Point(24, 338);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(412, 20);
            this.lblRole.TabIndex = 6;
            this.lblRole.Text = "Role";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(24, 360);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(412, 25);
            this.cmbRole.TabIndex = 7;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.ErrorMessage = "";
            this.txtPassword.InputText = "";
            this.txtPassword.IsPassword = true;
            this.txtPassword.LabelText = "Temporary Password (min. 8 characters)";
            this.txtPassword.Location = new System.Drawing.Point(24, 396);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = false;
            this.txtPassword.Size = new System.Drawing.Size(412, 78);
            this.txtPassword.TabIndex = 8;
            // 
            // btnCancel
            // 
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(192, 488);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.CornerRadius = 8;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(316, 488);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Message = "Saving employee...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(460, 548);
            this.loadingOverlay.TabIndex = 11;
            this.loadingOverlay.Visible = false;
            // 
            // UserEditorDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 548);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Employee";
            this.ResumeLayout(false);
        }
    }
}
