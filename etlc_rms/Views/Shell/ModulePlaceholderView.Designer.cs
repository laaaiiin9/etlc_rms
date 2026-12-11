namespace etlc_rms.Views.Shell
{
    partial class ModulePlaceholderView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.CardPanel pnlBody;
        private etlc_rms.Controls.EmptyState emptyState;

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
            this.pageHeader = new etlc_rms.Controls.PageHeader();
            this.pnlBody = new etlc_rms.Controls.CardPanel();
            this.emptyState = new etlc_rms.Controls.EmptyState();
            this.pnlBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(852, 72);
            this.pageHeader.Subtitle = "Module overview";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Module";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlBody.BorderThickness = 1;
            this.pnlBody.CardColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.emptyState);
            this.pnlBody.CornerRadius = 8;
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(24, 88);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16);
            this.pnlBody.Size = new System.Drawing.Size(852, 488);
            this.pnlBody.TabIndex = 1;
            // 
            // emptyState
            // 
            this.emptyState.ActionText = "";
            this.emptyState.BackColor = System.Drawing.Color.Transparent;
            this.emptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyState.IconGlyph = "\uE7B8";
            this.emptyState.Location = new System.Drawing.Point(16, 16);
            this.emptyState.Message = "This module is scheduled for an upcoming build phase.";
            this.emptyState.Name = "emptyState";
            this.emptyState.Size = new System.Drawing.Size(820, 456);
            this.emptyState.TabIndex = 0;
            this.emptyState.Title = "Module";
            // 
            // ModulePlaceholderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pageHeader);
            this.Name = "ModulePlaceholderView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(900, 600);
            this.pnlBody.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
