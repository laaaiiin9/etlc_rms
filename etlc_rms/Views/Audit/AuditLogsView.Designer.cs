namespace etlc_rms.Views.Audit
{
    partial class AuditLogsView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.CardPanel pnlCard;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpFilters;
        private etlc_rms.Controls.SearchBox searchLogs;
        private System.Windows.Forms.ComboBox cmbEntityFilter;
        private etlc_rms.Controls.RmsButton btnRefresh;
        private System.Windows.Forms.DataGridView dgvLogs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTimestamp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntityId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private etlc_rms.Controls.PaginationBar paginationBar;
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageHeader = new etlc_rms.Controls.PageHeader();
            this.pnlCard = new etlc_rms.Controls.CardPanel();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.colTimestamp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntityId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paginationBar = new etlc_rms.Controls.PaginationBar();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnRefresh = new etlc_rms.Controls.RmsButton();
            this.flpFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.searchLogs = new etlc_rms.Controls.SearchBox();
            this.cmbEntityFilter = new System.Windows.Forms.ComboBox();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.flpFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // Styles
            // 
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(228)))), ((int)(((byte)(230)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(952, 72);
            this.pageHeader.Subtitle = "Manager-only trail of system actions, record changes, archives, and restores.";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Audit Logs";
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlCard.BorderThickness = 1;
            this.pnlCard.CardColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.dgvLogs);
            this.pnlCard.Controls.Add(this.paginationBar);
            this.pnlCard.Controls.Add(this.pnlToolbar);
            this.pnlCard.CornerRadius = 8;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(24, 88);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCard.Size = new System.Drawing.Size(952, 548);
            this.pnlCard.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.btnRefresh);
            this.pnlToolbar.Controls.Add(this.flpFilters);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlToolbar.Size = new System.Drawing.Size(920, 52);
            this.pnlToolbar.TabIndex = 0;
            // 
            // flpFilters
            // 
            this.flpFilters.AutoSize = true;
            this.flpFilters.Controls.Add(this.searchLogs);
            this.flpFilters.Controls.Add(this.cmbEntityFilter);
            this.flpFilters.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpFilters.Location = new System.Drawing.Point(0, 0);
            this.flpFilters.Name = "flpFilters";
            this.flpFilters.Size = new System.Drawing.Size(480, 40);
            this.flpFilters.TabIndex = 0;
            this.flpFilters.WrapContents = false;
            // 
            // searchLogs
            // 
            this.searchLogs.Location = new System.Drawing.Point(0, 0);
            this.searchLogs.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.searchLogs.Name = "searchLogs";
            this.searchLogs.PlaceholderText = "Search user, action, entity, or notes...";
            this.searchLogs.Size = new System.Drawing.Size(280, 40);
            this.searchLogs.TabIndex = 0;
            this.searchLogs.SearchChanged += new System.EventHandler<string>(this.searchLogs_SearchChanged);
            // 
            // cmbEntityFilter
            // 
            this.cmbEntityFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEntityFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEntityFilter.Items.AddRange(new object[] {
            "All Entities",
            "User",
            "Role",
            "Category",
            "Product",
            "StockAdjustment",
            "Customer",
            "Promotion",
            "Sale",
            "CashierShift",
            "Supplier",
            "PurchaseOrder",
            "GoodsReceipt"});
            this.cmbEntityFilter.Location = new System.Drawing.Point(290, 6);
            this.cmbEntityFilter.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.cmbEntityFilter.Name = "cmbEntityFilter";
            this.cmbEntityFilter.Size = new System.Drawing.Size(172, 25);
            this.cmbEntityFilter.TabIndex = 1;
            this.cmbEntityFilter.SelectedIndexChanged += new System.EventHandler(this.cmbEntityFilter_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.CornerRadius = 6;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefresh.Location = new System.Drawing.Point(824, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvLogs
            // 
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.BackgroundColor = System.Drawing.Color.White;
            this.dgvLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLogs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLogs.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLogs.ColumnHeadersHeight = 40;
            this.dgvLogs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTimestamp,
            this.colUser,
            this.colAction,
            this.colEntity,
            this.colEntityId,
            this.colNotes});
            this.dgvLogs.DefaultCellStyle = rowStyle;
            this.dgvLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLogs.EnableHeadersVisualStyles = false;
            this.dgvLogs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvLogs.Location = new System.Drawing.Point(16, 68);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.RowHeadersVisible = false;
            this.dgvLogs.RowTemplate.Height = 40;
            this.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.Size = new System.Drawing.Size(920, 420);
            this.dgvLogs.TabIndex = 1;
            this.dgvLogs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLogs_CellDoubleClick);
            this.colTimestamp.FillWeight = 16F; this.colTimestamp.HeaderText = "Date & Time"; this.colTimestamp.Name = "colTimestamp";
            this.colUser.FillWeight = 14F; this.colUser.HeaderText = "User"; this.colUser.Name = "colUser";
            this.colAction.FillWeight = 22F; this.colAction.HeaderText = "Action"; this.colAction.Name = "colAction";
            this.colEntity.FillWeight = 14F; this.colEntity.HeaderText = "Entity"; this.colEntity.Name = "colEntity";
            this.colEntityId.FillWeight = 8F; this.colEntityId.HeaderText = "ID"; this.colEntityId.Name = "colEntityId";
            this.colNotes.FillWeight = 26F; this.colNotes.HeaderText = "Details"; this.colNotes.Name = "colNotes";
            // 
            // paginationBar
            // 
            this.paginationBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paginationBar.Location = new System.Drawing.Point(16, 488);
            this.paginationBar.Name = "paginationBar";
            this.paginationBar.PageSize = 50;
            this.paginationBar.Size = new System.Drawing.Size(920, 44);
            this.paginationBar.TabIndex = 2;
            this.paginationBar.PageChanged += new System.EventHandler<etlc_rms.Controls.PageChangedEventArgs>(this.paginationBar_PageChanged);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(24, 16);
            this.loadingOverlay.Message = "Loading audit logs...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(952, 620);
            this.loadingOverlay.TabIndex = 2;
            this.loadingOverlay.Visible = false;
            // 
            // AuditLogsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pageHeader);
            this.Name = "AuditLogsView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.flpFilters.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
