namespace etlc_rms.Views.Inventory
{
    partial class StockAdjustmentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.Label lblCounted;
        private System.Windows.Forms.NumericUpDown numCounted;
        private etlc_rms.Controls.RmsTextBox txtReason;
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
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.lblCounted = new System.Windows.Forms.Label();
            this.numCounted = new System.Windows.Forms.NumericUpDown();
            this.txtReason = new etlc_rms.Controls.RmsTextBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            ((System.ComponentModel.ISupportInitialize)(this.numCounted)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(392, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Record Stock Adjustment";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(24, 52);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblError.Size = new System.Drawing.Size(392, 36);
            this.lblError.TabIndex = 1;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;
            // 
            // lblProduct
            // 
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblProduct.Location = new System.Drawing.Point(24, 96);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(392, 20);
            this.lblProduct.TabIndex = 2;
            this.lblProduct.Text = "Product";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Location = new System.Drawing.Point(24, 118);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(392, 25);
            this.cmbProduct.TabIndex = 3;
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            // 
            // lblCurrentStock
            // 
            this.lblCurrentStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(30)))), ((int)(((byte)(43)))));
            this.lblCurrentStock.Location = new System.Drawing.Point(24, 152);
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.Size = new System.Drawing.Size(392, 22);
            this.lblCurrentStock.TabIndex = 4;
            this.lblCurrentStock.Text = "Current Stock: 0";
            // 
            // lblCounted
            // 
            this.lblCounted.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCounted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblCounted.Location = new System.Drawing.Point(24, 184);
            this.lblCounted.Name = "lblCounted";
            this.lblCounted.Size = new System.Drawing.Size(392, 20);
            this.lblCounted.TabIndex = 5;
            this.lblCounted.Text = "New Counted Quantity";
            // 
            // numCounted
            // 
            this.numCounted.DecimalPlaces = 0;
            this.numCounted.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numCounted.Location = new System.Drawing.Point(24, 206);
            this.numCounted.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numCounted.Name = "numCounted";
            this.numCounted.Size = new System.Drawing.Size(392, 25);
            this.numCounted.TabIndex = 6;
            this.numCounted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.Transparent;
            this.txtReason.LabelText = "Reason for Adjustment";
            this.txtReason.Location = new System.Drawing.Point(24, 244);
            this.txtReason.MaxLength = 500;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(392, 78);
            this.txtReason.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(172, 336);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(296, 336);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Submit";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Message = "Submitting stock adjustment...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(440, 396);
            this.loadingOverlay.TabIndex = 10;
            this.loadingOverlay.Visible = false;
            // 
            // StockAdjustmentDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 396);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.numCounted);
            this.Controls.Add(this.lblCounted);
            this.Controls.Add(this.lblCurrentStock);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockAdjustmentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Stock Adjustment";
            ((System.ComponentModel.ISupportInitialize)(this.numCounted)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
