namespace etlc_rms.Controls
{
    partial class InputPromptDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.NumericUpDown numValue;
        private System.Windows.Forms.TextBox txtSecondary;
        private etlc_rms.Controls.RmsButton btnCancel;
        private etlc_rms.Controls.RmsButton btnOk;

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
            this.lblPrompt = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.numValue = new System.Windows.Forms.NumericUpDown();
            this.txtSecondary = new System.Windows.Forms.TextBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnOk = new etlc_rms.Controls.RmsButton();
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPrompt
            // 
            this.lblPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrompt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblPrompt.Location = new System.Drawing.Point(20, 16);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Size = new System.Drawing.Size(340, 40);
            this.lblPrompt.TabIndex = 0;
            this.lblPrompt.Text = "Enter value:";
            // 
            // txtValue
            // 
            this.txtValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValue.Location = new System.Drawing.Point(20, 62);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(340, 25);
            this.txtValue.TabIndex = 1;
            // 
            // numValue
            // 
            this.numValue.DecimalPlaces = 2;
            this.numValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numValue.Location = new System.Drawing.Point(20, 62);
            this.numValue.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numValue.Name = "numValue";
            this.numValue.Size = new System.Drawing.Size(340, 25);
            this.numValue.TabIndex = 2;
            this.numValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numValue.Visible = false;
            // 
            // txtSecondary
            // 
            this.txtSecondary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecondary.Location = new System.Drawing.Point(20, 98);
            this.txtSecondary.Name = "txtSecondary";
            this.txtSecondary.Size = new System.Drawing.Size(340, 25);
            this.txtSecondary.TabIndex = 3;
            this.txtSecondary.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(148, 140);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 38);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.CornerRadius = 8;
            this.btnOk.Location = new System.Drawing.Point(256, 140);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(104, 38);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "Confirm";
            this.btnOk.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // InputPromptDialog
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(380, 198);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtSecondary);
            this.Controls.Add(this.numValue);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.lblPrompt);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InputPromptDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Input";
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
