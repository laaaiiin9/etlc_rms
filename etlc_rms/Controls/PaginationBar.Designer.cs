namespace etlc_rms.Controls
{
    partial class PaginationBar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel flpRight;
        private System.Windows.Forms.Label lblPerPage;
        private System.Windows.Forms.ComboBox cmbPageSize;
        private etlc_rms.Controls.RmsButton btnPrevious;
        private System.Windows.Forms.Label lblPageInfo;
        private etlc_rms.Controls.RmsButton btnNext;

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
            this.lblSummary = new System.Windows.Forms.Label();
            this.flpRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPerPage = new System.Windows.Forms.Label();
            this.cmbPageSize = new System.Windows.Forms.ComboBox();
            this.btnPrevious = new etlc_rms.Controls.RmsButton();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnNext = new etlc_rms.Controls.RmsButton();
            this.flpRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSummary.Location = new System.Drawing.Point(0, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(220, 44);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "Showing 0 results";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpRight
            // 
            this.flpRight.AutoSize = true;
            this.flpRight.Controls.Add(this.lblPerPage);
            this.flpRight.Controls.Add(this.cmbPageSize);
            this.flpRight.Controls.Add(this.btnPrevious);
            this.flpRight.Controls.Add(this.lblPageInfo);
            this.flpRight.Controls.Add(this.btnNext);
            this.flpRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpRight.Location = new System.Drawing.Point(344, 0);
            this.flpRight.Name = "flpRight";
            this.flpRight.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpRight.Size = new System.Drawing.Size(456, 44);
            this.flpRight.TabIndex = 1;
            this.flpRight.WrapContents = false;
            // 
            // lblPerPage
            // 
            this.lblPerPage.AutoSize = true;
            this.lblPerPage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblPerPage.Location = new System.Drawing.Point(3, 12);
            this.lblPerPage.Margin = new System.Windows.Forms.Padding(3, 8, 6, 0);
            this.lblPerPage.Name = "lblPerPage";
            this.lblPerPage.Size = new System.Drawing.Size(37, 15);
            this.lblPerPage.TabIndex = 0;
            this.lblPerPage.Text = "Rows:";
            // 
            // cmbPageSize
            // 
            this.cmbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPageSize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPageSize.FormattingEnabled = true;
            this.cmbPageSize.Items.AddRange(new object[] {
            "10",
            "25",
            "50",
            "100"});
            this.cmbPageSize.Location = new System.Drawing.Point(46, 8);
            this.cmbPageSize.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.cmbPageSize.Name = "cmbPageSize";
            this.cmbPageSize.Size = new System.Drawing.Size(64, 24);
            this.cmbPageSize.TabIndex = 1;
            this.cmbPageSize.SelectedIndexChanged += new System.EventHandler(this.cmbPageSize_SelectedIndexChanged);
            // 
            // btnPrevious
            // 
            this.btnPrevious.CornerRadius = 6;
            this.btnPrevious.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrevious.Location = new System.Drawing.Point(126, 6);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(84, 32);
            this.btnPrevious.TabIndex = 2;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblPageInfo.Location = new System.Drawing.Point(218, 6);
            this.lblPageInfo.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(96, 32);
            this.lblPageInfo.TabIndex = 3;
            this.lblPageInfo.Text = "Page 1 of 1";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            this.btnNext.CornerRadius = 6;
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(322, 6);
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(84, 32);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // PaginationBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.flpRight);
            this.Controls.Add(this.lblSummary);
            this.Name = "PaginationBar";
            this.Size = new System.Drawing.Size(800, 44);
            this.flpRight.ResumeLayout(false);
            this.flpRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
