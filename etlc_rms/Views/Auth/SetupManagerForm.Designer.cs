namespace etlc_rms.Views.Auth
{
    partial class SetupManagerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblErrorBanner;
        private etlc_rms.Controls.RmsTextBox txtStoreName;
        private etlc_rms.Controls.RmsTextBox txtFullName;
        private etlc_rms.Controls.RmsTextBox txtUsername;
        private etlc_rms.Controls.RmsTextBox txtPassword;
        private etlc_rms.Controls.RmsTextBox txtConfirmPassword;
        private etlc_rms.Controls.RmsButton btnCreate;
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblErrorBanner = new System.Windows.Forms.Label();
            this.txtStoreName = new etlc_rms.Controls.RmsTextBox();
            this.txtFullName = new etlc_rms.Controls.RmsTextBox();
            this.txtUsername = new etlc_rms.Controls.RmsTextBox();
            this.txtPassword = new etlc_rms.Controls.RmsTextBox();
            this.txtConfirmPassword = new etlc_rms.Controls.RmsTextBox();
            this.btnCreate = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(30)))), ((int)(((byte)(43)))));
            this.lblHeading.Location = new System.Drawing.Point(40, 24);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(400, 32);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "First-Time Store Setup";
            // 
            // lblSub
            // 
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSub.Location = new System.Drawing.Point(42, 58);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(398, 22);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Create your initial Manager account to get started.";
            // 
            // lblErrorBanner
            // 
            this.lblErrorBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblErrorBanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblErrorBanner.Location = new System.Drawing.Point(40, 86);
            this.lblErrorBanner.Name = "lblErrorBanner";
            this.lblErrorBanner.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblErrorBanner.Size = new System.Drawing.Size(400, 38);
            this.lblErrorBanner.TabIndex = 2;
            this.lblErrorBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblErrorBanner.Visible = false;
            // 
            // txtStoreName
            // 
            this.txtStoreName.BackColor = System.Drawing.Color.Transparent;
            this.txtStoreName.ErrorMessage = "";
            this.txtStoreName.InputText = "ETLC Retail Store";
            this.txtStoreName.IsPassword = false;
            this.txtStoreName.LabelText = "Store Name";
            this.txtStoreName.Location = new System.Drawing.Point(40, 130);
            this.txtStoreName.MaxLength = 200;
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.ReadOnly = false;
            this.txtStoreName.Size = new System.Drawing.Size(400, 78);
            this.txtStoreName.TabIndex = 3;
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.Transparent;
            this.txtFullName.ErrorMessage = "";
            this.txtFullName.InputText = "";
            this.txtFullName.IsPassword = false;
            this.txtFullName.LabelText = "Manager Full Name";
            this.txtFullName.Location = new System.Drawing.Point(40, 212);
            this.txtFullName.MaxLength = 150;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.ReadOnly = false;
            this.txtFullName.Size = new System.Drawing.Size(400, 78);
            this.txtFullName.TabIndex = 4;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
            this.txtUsername.ErrorMessage = "";
            this.txtUsername.InputText = "";
            this.txtUsername.IsPassword = false;
            this.txtUsername.LabelText = "Manager Username";
            this.txtUsername.Location = new System.Drawing.Point(40, 294);
            this.txtUsername.MaxLength = 64;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = false;
            this.txtUsername.Size = new System.Drawing.Size(400, 78);
            this.txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.ErrorMessage = "";
            this.txtPassword.InputText = "";
            this.txtPassword.IsPassword = true;
            this.txtPassword.LabelText = "Password (min. 8 characters)";
            this.txtPassword.Location = new System.Drawing.Point(40, 376);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = false;
            this.txtPassword.Size = new System.Drawing.Size(400, 78);
            this.txtPassword.TabIndex = 6;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtConfirmPassword.ErrorMessage = "";
            this.txtConfirmPassword.InputText = "";
            this.txtConfirmPassword.IsPassword = true;
            this.txtConfirmPassword.LabelText = "Confirm Password";
            this.txtConfirmPassword.Location = new System.Drawing.Point(40, 458);
            this.txtConfirmPassword.MaxLength = 128;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.ReadOnly = false;
            this.txtConfirmPassword.Size = new System.Drawing.Size(400, 78);
            this.txtConfirmPassword.TabIndex = 7;
            // 
            // btnCreate
            // 
            this.btnCreate.CornerRadius = 8;
            this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.Location = new System.Drawing.Point(40, 548);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(400, 44);
            this.btnCreate.TabIndex = 8;
            this.btnCreate.Text = "Create Manager Account";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Message = "Creating Manager account...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(480, 620);
            this.loadingOverlay.TabIndex = 9;
            this.loadingOverlay.Visible = false;
            // 
            // SetupManagerForm
            // 
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 620);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtStoreName);
            this.Controls.Add(this.lblErrorBanner);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SetupManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "First-Time Setup - ETLC RMS";
            this.ResumeLayout(false);
        }
    }
}
