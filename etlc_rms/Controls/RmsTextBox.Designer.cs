namespace etlc_rms.Controls
{
    partial class RmsTextBox
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblCaption;
        private etlc_rms.Controls.CardPanel pnlBorder;
        private System.Windows.Forms.Label lblPrefix;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnTogglePassword;
        private System.Windows.Forms.Label lblError;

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
            this.lblCaption = new System.Windows.Forms.Label();
            this.pnlBorder = new etlc_rms.Controls.CardPanel();
            this.lblPrefix = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnTogglePassword = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.pnlBorder.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCaption
            // 
            this.lblCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblCaption.Location = new System.Drawing.Point(0, 0);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCaption.Size = new System.Drawing.Size(280, 22);
            this.lblCaption.TabIndex = 0;
            this.lblCaption.Text = "Label";
            // 
            // pnlBorder
            // 
            this.pnlBorder.BackColor = System.Drawing.Color.White;
            this.pnlBorder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlBorder.BorderThickness = 1;
            this.pnlBorder.CardColor = System.Drawing.Color.White;
            this.pnlBorder.Controls.Add(this.txtInput);
            this.pnlBorder.Controls.Add(this.lblPrefix);
            this.pnlBorder.Controls.Add(this.btnTogglePassword);
            this.pnlBorder.CornerRadius = 6;
            this.pnlBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBorder.Location = new System.Drawing.Point(0, 22);
            this.pnlBorder.Name = "pnlBorder";
            this.pnlBorder.Padding = new System.Windows.Forms.Padding(10, 8, 8, 8);
            this.pnlBorder.Size = new System.Drawing.Size(280, 38);
            this.pnlBorder.TabIndex = 1;
            // 
            // lblPrefix
            // 
            this.lblPrefix.AutoSize = true;
            this.lblPrefix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.lblPrefix.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblPrefix.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrefix.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(78)))), ((int)(((byte)(82)))));
            this.lblPrefix.Location = new System.Drawing.Point(10, 8);
            this.lblPrefix.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblPrefix.Name = "lblPrefix";
            this.lblPrefix.Padding = new System.Windows.Forms.Padding(6, 2, 8, 2);
            this.lblPrefix.Size = new System.Drawing.Size(42, 22);
            this.lblPrefix.TabIndex = 2;
            this.lblPrefix.Text = "";
            this.lblPrefix.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPrefix.Visible = false;
            // 
            // txtInput
            // 
            this.txtInput.BackColor = System.Drawing.Color.White;
            this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInput.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.txtInput.Location = new System.Drawing.Point(10, 8);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(230, 18);
            this.txtInput.TabIndex = 0;
            this.txtInput.TextChanged += new System.EventHandler(this.txtInput_TextChanged);
            this.txtInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            this.txtInput.Enter += new System.EventHandler(this.txtInput_Enter);
            this.txtInput.Leave += new System.EventHandler(this.txtInput_Leave);
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.AccessibleName = "Toggle password visibility";
            this.btnTogglePassword.BackColor = System.Drawing.Color.White;
            this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassword.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnTogglePassword.FlatAppearance.BorderSize = 0;
            this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassword.Font = new System.Drawing.Font("Segoe MDL2 Assets", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTogglePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btnTogglePassword.Location = new System.Drawing.Point(240, 8);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(32, 22);
            this.btnTogglePassword.TabIndex = 1;
            this.btnTogglePassword.TabStop = false;
            this.btnTogglePassword.Text = "\uE7B3";
            this.btnTogglePassword.UseVisualStyleBackColor = false;
            this.btnTogglePassword.Visible = false;
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // lblError
            // 
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(0, 60);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(2, 3, 0, 0);
            this.lblError.Size = new System.Drawing.Size(280, 18);
            this.lblError.TabIndex = 2;
            this.lblError.Visible = false;
            // 
            // RmsTextBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pnlBorder);
            this.Controls.Add(this.lblCaption);
            this.Name = "RmsTextBox";
            this.Size = new System.Drawing.Size(280, 78);
            this.pnlBorder.ResumeLayout(false);
            this.pnlBorder.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
