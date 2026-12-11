namespace etlc_rms.Controls
{
    partial class PageHeader
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTitles;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Panel pnlDivider;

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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTitles = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlContent.SuspendLayout();
            this.pnlTitles.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.pnlTitles);
            this.pnlContent.Controls.Add(this.flpActions);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.pnlContent.Size = new System.Drawing.Size(800, 71);
            this.pnlContent.TabIndex = 0;
            // 
            // flpActions
            // 
            this.flpActions.AutoSize = true;
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(600, 4);
            this.flpActions.MinimumSize = new System.Drawing.Size(200, 0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpActions.Size = new System.Drawing.Size(200, 55);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;
            // 
            // pnlTitles
            // 
            this.pnlTitles.Controls.Add(this.lblSubtitle);
            this.pnlTitles.Controls.Add(this.lblTitle);
            this.pnlTitles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTitles.Location = new System.Drawing.Point(0, 4);
            this.pnlTitles.Name = "pnlTitles";
            this.pnlTitles.Size = new System.Drawing.Size(600, 55);
            this.pnlTitles.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Page Title";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(600, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Page subtitle";
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 71);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(800, 1);
            this.pnlDivider.TabIndex = 1;
            // 
            // PageHeader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlDivider);
            this.Name = "PageHeader";
            this.Size = new System.Drawing.Size(800, 72);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlTitles.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
