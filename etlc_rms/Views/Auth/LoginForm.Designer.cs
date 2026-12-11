namespace etlc_rms.Views.Auth
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblErrorBanner;
        private etlc_rms.Controls.RmsTextBox txtUsername;
        private etlc_rms.Controls.RmsTextBox txtPassword;
        private etlc_rms.Controls.RmsButton btnSignIn;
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblErrorBanner = new System.Windows.Forms.Label();
            this.txtUsername = new etlc_rms.Controls.RmsTextBox();
            this.txtPassword = new etlc_rms.Controls.RmsTextBox();
            this.btnSignIn = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(30)))), ((int)(((byte)(43)))));
            this.lblWelcome.Location = new System.Drawing.Point(40, 32);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(380, 34);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "ETLC RMS — Sign In";
            // 
            // lblStoreName
            // 
            this.lblStoreName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoreName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblStoreName.Location = new System.Drawing.Point(42, 70);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(378, 22);
            this.lblStoreName.TabIndex = 1;
            this.lblStoreName.Text = "Retail Management System";
            // 
            // lblSub
            // 
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSub.Location = new System.Drawing.Point(42, 94);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(378, 22);
            this.lblSub.TabIndex = 2;
            this.lblSub.Text = "Enter your staff credentials to continue.";
            // 
            // lblErrorBanner
            // 
            this.lblErrorBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblErrorBanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblErrorBanner.Location = new System.Drawing.Point(40, 124);
            this.lblErrorBanner.Name = "lblErrorBanner";
            this.lblErrorBanner.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.lblErrorBanner.Size = new System.Drawing.Size(380, 44);
            this.lblErrorBanner.TabIndex = 3;
            this.lblErrorBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblErrorBanner.Visible = false;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
            this.txtUsername.ErrorMessage = "";
            this.txtUsername.InputText = "";
            this.txtUsername.IsPassword = false;
            this.txtUsername.LabelText = "Username";
            this.txtUsername.Location = new System.Drawing.Point(40, 176);
            this.txtUsername.MaxLength = 64;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = false;
            this.txtUsername.Size = new System.Drawing.Size(380, 78);
            this.txtUsername.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.ErrorMessage = "";
            this.txtPassword.InputText = "";
            this.txtPassword.IsPassword = true;
            this.txtPassword.LabelText = "Password";
            this.txtPassword.Location = new System.Drawing.Point(40, 262);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = false;
            this.txtPassword.Size = new System.Drawing.Size(380, 78);
            this.txtPassword.TabIndex = 5;
            // 
            // btnSignIn
            // 
            this.btnSignIn.CornerRadius = 8;
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignIn.Location = new System.Drawing.Point(40, 360);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(380, 44);
            this.btnSignIn.TabIndex = 6;
            this.btnSignIn.Text = "Sign In";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Message = "Signing in...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(460, 444);
            this.loadingOverlay.TabIndex = 7;
            this.loadingOverlay.Visible = false;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 444);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSignIn);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblErrorBanner);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblStoreName);
            this.Controls.Add(this.lblWelcome);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign In - ETLC RMS";
            this.ResumeLayout(false);
        }
    }
}
