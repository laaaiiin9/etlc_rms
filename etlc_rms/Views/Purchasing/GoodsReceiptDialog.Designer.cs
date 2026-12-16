namespace etlc_rms.Views.Purchasing
{
    partial class GoodsReceiptDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblError;
        private etlc_rms.Controls.RmsTextBox txtDeliveryNote;
        private System.Windows.Forms.DataGridView dgvLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrProd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrOrdered;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrPrev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrAccepted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrDamaged;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrMissing;
        private System.Windows.Forms.CheckBox chkOverReceive;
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
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtDeliveryNote = new etlc_rms.Controls.RmsTextBox();
            this.dgvLines = new System.Windows.Forms.DataGridView();
            this.colGrProd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrOrdered = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrPrev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrAccepted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrDamaged = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrMissing = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkOverReceive = new System.Windows.Forms.CheckBox();
            this.btnCancel = new etlc_rms.Controls.RmsButton();
            this.btnSave = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(672, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Receive Goods";
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSupplier.Location = new System.Drawing.Point(24, 46);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(672, 22);
            this.lblSupplier.TabIndex = 1;
            this.lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(24, 72);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(672, 34);
            this.lblError.TabIndex = 2;
            this.lblError.Visible = false;
            this.txtDeliveryNote.LabelText = "Delivery Note / DR # (optional)";
            this.txtDeliveryNote.Location = new System.Drawing.Point(24, 110);
            this.txtDeliveryNote.Name = "txtDeliveryNote";
            this.txtDeliveryNote.Size = new System.Drawing.Size(320, 78);
            this.txtDeliveryNote.TabIndex = 3;
            this.dgvLines.AllowUserToAddRows = false;
            this.dgvLines.AllowUserToDeleteRows = false;
            this.dgvLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLines.BackgroundColor = System.Drawing.Color.White;
            this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGrProd, this.colGrOrdered, this.colGrPrev, this.colGrAccepted, this.colGrDamaged, this.colGrMissing});
            this.dgvLines.Location = new System.Drawing.Point(24, 196);
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersVisible = false;
            this.dgvLines.Size = new System.Drawing.Size(672, 240);
            this.dgvLines.TabIndex = 4;
            this.dgvLines.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLines_CellEndEdit);
            this.colGrProd.FillWeight = 34F; this.colGrProd.HeaderText = "Product"; this.colGrProd.Name = "colGrProd"; this.colGrProd.ReadOnly = true;
            this.colGrOrdered.FillWeight = 13F; this.colGrOrdered.HeaderText = "Ordered"; this.colGrOrdered.Name = "colGrOrdered"; this.colGrOrdered.ReadOnly = true;
            this.colGrPrev.FillWeight = 13F; this.colGrPrev.HeaderText = "Prev Recv"; this.colGrPrev.Name = "colGrPrev"; this.colGrPrev.ReadOnly = true;
            this.colGrAccepted.FillWeight = 14F; this.colGrAccepted.HeaderText = "Accepted"; this.colGrAccepted.Name = "colGrAccepted";
            this.colGrDamaged.FillWeight = 13F; this.colGrDamaged.HeaderText = "Damaged"; this.colGrDamaged.Name = "colGrDamaged";
            this.colGrMissing.FillWeight = 13F; this.colGrMissing.HeaderText = "Missing"; this.colGrMissing.Name = "colGrMissing";
            this.chkOverReceive.AutoSize = true;
            this.chkOverReceive.Location = new System.Drawing.Point(24, 448);
            this.chkOverReceive.Name = "chkOverReceive";
            this.chkOverReceive.Size = new System.Drawing.Size(244, 23);
            this.chkOverReceive.TabIndex = 5;
            this.chkOverReceive.Text = "Approve over-receiving (Manager only)";
            this.chkOverReceive.Visible = false;
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(452, 468);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(116, 40);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnSave.CornerRadius = 8;
            this.btnSave.Location = new System.Drawing.Point(576, 468);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Post Receipt";
            this.btnSave.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(0, 0);
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(720, 528);
            this.loadingOverlay.TabIndex = 8;
            this.loadingOverlay.Visible = false;
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(720, 528);
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.chkOverReceive);
            this.Controls.Add(this.dgvLines);
            this.Controls.Add(this.txtDeliveryNote);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GoodsReceiptDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receive Goods";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
