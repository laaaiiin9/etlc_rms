namespace etlc_rms.Views.Crm
{
    partial class CrmView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.RmsTabControl tabCrm;
        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.TabPage tabPromotions;
        private etlc_rms.Controls.CardPanel pnlCustCard;
        private System.Windows.Forms.Panel pnlCustToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpCustFilters;
        private etlc_rms.Controls.SearchBox searchCustomers;
        private System.Windows.Forms.ComboBox cmbCustStatusFilter;
        private System.Windows.Forms.CheckBox chkShowArchivedCustomers;
        private System.Windows.Forms.FlowLayoutPanel flpCustActions;
        private etlc_rms.Controls.RmsButton btnAddCustomer;
        private etlc_rms.Controls.RmsButton btnEditCustomer;
        private etlc_rms.Controls.RmsButton btnAdjustPoints;
        private etlc_rms.Controls.RmsButton btnArchiveCustomer;
        private etlc_rms.Controls.RmsButton btnRestoreCustomer;
        private System.Windows.Forms.Panel pnlCustGridHost;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustPoints;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustSpent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustVisits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustLastVisit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustStatus;
        private etlc_rms.Controls.EmptyState emptyCustomers;
        private etlc_rms.Controls.PaginationBar paginationCustomers;
        private etlc_rms.Controls.CardPanel pnlPromoCard;
        private System.Windows.Forms.Panel pnlPromoToolbar;
        private etlc_rms.Controls.SearchBox searchPromotions;
        private System.Windows.Forms.ComboBox cmbPromoStatusFilter;
        private System.Windows.Forms.DataGridView dgvPromotions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoEnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromoStatus;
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
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageHeader = new etlc_rms.Controls.PageHeader();
            this.tabCrm = new etlc_rms.Controls.RmsTabControl();
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.pnlCustCard = new etlc_rms.Controls.CardPanel();
            this.pnlCustGridHost = new System.Windows.Forms.Panel();
            this.emptyCustomers = new etlc_rms.Controls.EmptyState();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.colCustNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustPoints = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustSpent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustVisits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustLastVisit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paginationCustomers = new etlc_rms.Controls.PaginationBar();
            this.pnlCustToolbar = new System.Windows.Forms.Panel();
            this.flpCustFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.searchCustomers = new etlc_rms.Controls.SearchBox();
            this.cmbCustStatusFilter = new System.Windows.Forms.ComboBox();
            this.chkShowArchivedCustomers = new System.Windows.Forms.CheckBox();
            this.flpCustActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRestoreCustomer = new etlc_rms.Controls.RmsButton();
            this.btnArchiveCustomer = new etlc_rms.Controls.RmsButton();
            this.btnAdjustPoints = new etlc_rms.Controls.RmsButton();
            this.btnEditCustomer = new etlc_rms.Controls.RmsButton();
            this.btnAddCustomer = new etlc_rms.Controls.RmsButton();
            this.tabPromotions = new System.Windows.Forms.TabPage();
            this.pnlPromoCard = new etlc_rms.Controls.CardPanel();
            this.pnlPromoToolbar = new System.Windows.Forms.Panel();
            this.cmbPromoStatusFilter = new System.Windows.Forms.ComboBox();
            this.searchPromotions = new etlc_rms.Controls.SearchBox();
            this.dgvPromotions = new System.Windows.Forms.DataGridView();
            this.colPromoCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromoStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.tabCrm.SuspendLayout();
            this.tabCustomers.SuspendLayout();
            this.pnlCustCard.SuspendLayout();
            this.pnlCustGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlCustToolbar.SuspendLayout();
            this.flpCustFilters.SuspendLayout();
            this.flpCustActions.SuspendLayout();
            this.tabPromotions.SuspendLayout();
            this.pnlPromoCard.SuspendLayout();
            this.pnlPromoToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromotions)).BeginInit();
            this.SuspendLayout();
            // 
            // Styles
            // 
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(228)))), ((int)(((byte)(230)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(952, 72);
            this.pageHeader.Subtitle = "Manage registered customers, loyalty balances, and active promotions.";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "CRM & Loyalty";
            // 
            // tabCrm
            // 
            this.tabCrm.Controls.Add(this.tabCustomers);
            this.tabCrm.Controls.Add(this.tabPromotions);
            this.tabCrm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCrm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabCrm.Location = new System.Drawing.Point(24, 88);
            this.tabCrm.Name = "tabCrm";
            this.tabCrm.SelectedIndex = 0;
            this.tabCrm.Size = new System.Drawing.Size(952, 548);
            this.tabCrm.TabIndex = 1;
            // 
            // tabCustomers
            // 
            this.tabCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabCustomers.Controls.Add(this.pnlCustCard);
            this.tabCustomers.Location = new System.Drawing.Point(4, 26);
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabCustomers.Size = new System.Drawing.Size(944, 518);
            this.tabCustomers.TabIndex = 0;
            this.tabCustomers.Text = "Customers";
            // 
            // pnlCustCard
            // 
            this.pnlCustCard.BackColor = System.Drawing.Color.White;
            this.pnlCustCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlCustCard.BorderThickness = 1;
            this.pnlCustCard.CardColor = System.Drawing.Color.White;
            this.pnlCustCard.Controls.Add(this.pnlCustGridHost);
            this.pnlCustCard.Controls.Add(this.paginationCustomers);
            this.pnlCustCard.Controls.Add(this.pnlCustToolbar);
            this.pnlCustCard.CornerRadius = 8;
            this.pnlCustCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustCard.Location = new System.Drawing.Point(0, 12);
            this.pnlCustCard.Name = "pnlCustCard";
            this.pnlCustCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCustCard.Size = new System.Drawing.Size(944, 506);
            this.pnlCustCard.TabIndex = 0;
            // 
            // pnlCustToolbar
            // 
            this.pnlCustToolbar.Controls.Add(this.flpCustActions);
            this.pnlCustToolbar.Controls.Add(this.flpCustFilters);
            this.pnlCustToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlCustToolbar.Name = "pnlCustToolbar";
            this.pnlCustToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlCustToolbar.Size = new System.Drawing.Size(912, 52);
            this.pnlCustToolbar.TabIndex = 0;
            // 
            // flpCustFilters
            // 
            this.flpCustFilters.AutoSize = true;
            this.flpCustFilters.Controls.Add(this.searchCustomers);
            this.flpCustFilters.Controls.Add(this.cmbCustStatusFilter);
            this.flpCustFilters.Controls.Add(this.chkShowArchivedCustomers);
            this.flpCustFilters.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpCustFilters.Location = new System.Drawing.Point(0, 0);
            this.flpCustFilters.Name = "flpCustFilters";
            this.flpCustFilters.Size = new System.Drawing.Size(440, 40);
            this.flpCustFilters.TabIndex = 0;
            this.flpCustFilters.WrapContents = false;
            // 
            // searchCustomers
            // 
            this.searchCustomers.BackColor = System.Drawing.Color.Transparent;
            this.searchCustomers.DebounceMs = 300;
            this.searchCustomers.Location = new System.Drawing.Point(0, 0);
            this.searchCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.searchCustomers.Name = "searchCustomers";
            this.searchCustomers.PlaceholderText = "Search name, #, phone, email...";
            this.searchCustomers.Size = new System.Drawing.Size(210, 40);
            this.searchCustomers.TabIndex = 0;
            this.searchCustomers.SearchChanged += new System.EventHandler<string>(this.searchCustomers_SearchChanged);
            // 
            // cmbCustStatusFilter
            // 
            this.cmbCustStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCustStatusFilter.Items.AddRange(new object[] {
            "All Status",
            "Active Only",
            "Inactive Only"});
            this.cmbCustStatusFilter.Location = new System.Drawing.Point(218, 6);
            this.cmbCustStatusFilter.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.cmbCustStatusFilter.Name = "cmbCustStatusFilter";
            this.cmbCustStatusFilter.Size = new System.Drawing.Size(112, 25);
            this.cmbCustStatusFilter.TabIndex = 1;
            this.cmbCustStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCustStatusFilter_SelectedIndexChanged);
            // 
            // chkShowArchivedCustomers
            // 
            this.chkShowArchivedCustomers.AutoSize = true;
            this.chkShowArchivedCustomers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowArchivedCustomers.Location = new System.Drawing.Point(338, 9);
            this.chkShowArchivedCustomers.Margin = new System.Windows.Forms.Padding(0, 9, 4, 0);
            this.chkShowArchivedCustomers.Name = "chkShowArchivedCustomers";
            this.chkShowArchivedCustomers.Size = new System.Drawing.Size(108, 22);
            this.chkShowArchivedCustomers.TabIndex = 2;
            this.chkShowArchivedCustomers.Text = "Show Archived";
            this.chkShowArchivedCustomers.CheckedChanged += new System.EventHandler(this.chkShowArchivedCustomers_CheckedChanged);
            // 
            // flpCustActions
            // 
            this.flpCustActions.AutoSize = true;
            this.flpCustActions.Controls.Add(this.btnRestoreCustomer);
            this.flpCustActions.Controls.Add(this.btnArchiveCustomer);
            this.flpCustActions.Controls.Add(this.btnAdjustPoints);
            this.flpCustActions.Controls.Add(this.btnEditCustomer);
            this.flpCustActions.Controls.Add(this.btnAddCustomer);
            this.flpCustActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpCustActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpCustActions.Location = new System.Drawing.Point(520, 0);
            this.flpCustActions.Name = "flpCustActions";
            this.flpCustActions.Size = new System.Drawing.Size(392, 40);
            this.flpCustActions.TabIndex = 1;
            this.flpCustActions.WrapContents = false;
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.CornerRadius = 6;
            this.btnAddCustomer.Location = new System.Drawing.Point(244, 0);
            this.btnAddCustomer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(148, 38);
            this.btnAddCustomer.TabIndex = 0;
            this.btnAddCustomer.Text = "+ Register Customer";
            this.btnAddCustomer.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // btnEditCustomer
            // 
            this.btnEditCustomer.CornerRadius = 6;
            this.btnEditCustomer.Enabled = false;
            this.btnEditCustomer.Location = new System.Drawing.Point(148, 0);
            this.btnEditCustomer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEditCustomer.Name = "btnEditCustomer";
            this.btnEditCustomer.Size = new System.Drawing.Size(88, 38);
            this.btnEditCustomer.TabIndex = 1;
            this.btnEditCustomer.Text = "Edit";
            this.btnEditCustomer.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnEditCustomer.Click += new System.EventHandler(this.btnEditCustomer_Click);
            // 
            // btnAdjustPoints
            // 
            this.btnAdjustPoints.CornerRadius = 6;
            this.btnAdjustPoints.Enabled = false;
            this.btnAdjustPoints.Location = new System.Drawing.Point(16, 0);
            this.btnAdjustPoints.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAdjustPoints.Name = "btnAdjustPoints";
            this.btnAdjustPoints.Size = new System.Drawing.Size(124, 38);
            this.btnAdjustPoints.TabIndex = 2;
            this.btnAdjustPoints.Text = "Adjust Points";
            this.btnAdjustPoints.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnAdjustPoints.Click += new System.EventHandler(this.btnAdjustPoints_Click);
            // 
            // btnArchiveCustomer
            // 
            this.btnArchiveCustomer.CornerRadius = 6;
            this.btnArchiveCustomer.Enabled = false;
            this.btnArchiveCustomer.Location = new System.Drawing.Point(0, 0);
            this.btnArchiveCustomer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnArchiveCustomer.Name = "btnArchiveCustomer";
            this.btnArchiveCustomer.Size = new System.Drawing.Size(96, 38);
            this.btnArchiveCustomer.TabIndex = 3;
            this.btnArchiveCustomer.Text = "Deactivate";
            this.btnArchiveCustomer.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnArchiveCustomer.Click += new System.EventHandler(this.btnArchiveCustomer_Click);
            // 
            // btnRestoreCustomer
            // 
            this.btnRestoreCustomer.CornerRadius = 6;
            this.btnRestoreCustomer.Enabled = false;
            this.btnRestoreCustomer.Location = new System.Drawing.Point(0, 0);
            this.btnRestoreCustomer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRestoreCustomer.Name = "btnRestoreCustomer";
            this.btnRestoreCustomer.Size = new System.Drawing.Size(80, 38);
            this.btnRestoreCustomer.TabIndex = 4;
            this.btnRestoreCustomer.Text = "Restore";
            this.btnRestoreCustomer.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnRestoreCustomer.Click += new System.EventHandler(this.btnRestoreCustomer_Click);
            // 
            // pnlCustGridHost
            // 
            this.pnlCustGridHost.Controls.Add(this.emptyCustomers);
            this.pnlCustGridHost.Controls.Add(this.dgvCustomers);
            this.pnlCustGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustGridHost.Location = new System.Drawing.Point(16, 68);
            this.pnlCustGridHost.Name = "pnlCustGridHost";
            this.pnlCustGridHost.Size = new System.Drawing.Size(912, 378);
            this.pnlCustGridHost.TabIndex = 1;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvCustomers.ColumnHeadersHeight = 40;
            this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustNo,
            this.colCustName,
            this.colCustPhone,
            this.colCustPoints,
            this.colCustSpent,
            this.colCustVisits,
            this.colCustLastVisit,
            this.colCustStatus});
            this.dgvCustomers.DefaultCellStyle = rowStyle;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.EnableHeadersVisualStyles = false;
            this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvCustomers.Location = new System.Drawing.Point(0, 0);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.RowTemplate.Height = 40;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(912, 378);
            this.dgvCustomers.TabIndex = 0;
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
            this.dgvCustomers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellDoubleClick);
            // 
            // colCustNo
            // 
            this.colCustNo.FillWeight = 13F;
            this.colCustNo.HeaderText = "Customer #";
            this.colCustNo.Name = "colCustNo";
            // 
            // colCustName
            // 
            this.colCustName.FillWeight = 22F;
            this.colCustName.HeaderText = "Name";
            this.colCustName.Name = "colCustName";
            // 
            // colCustPhone
            // 
            this.colCustPhone.FillWeight = 14F;
            this.colCustPhone.HeaderText = "Phone";
            this.colCustPhone.Name = "colCustPhone";
            // 
            // colCustPoints
            // 
            this.colCustPoints.DefaultCellStyle = numStyle;
            this.colCustPoints.FillWeight = 11F;
            this.colCustPoints.HeaderText = "Points";
            this.colCustPoints.Name = "colCustPoints";
            // 
            // colCustSpent
            // 
            this.colCustSpent.DefaultCellStyle = numStyle;
            this.colCustSpent.FillWeight = 13F;
            this.colCustSpent.HeaderText = "Total Spent";
            this.colCustSpent.Name = "colCustSpent";
            // 
            // colCustVisits
            // 
            this.colCustVisits.DefaultCellStyle = numStyle;
            this.colCustVisits.FillWeight = 8F;
            this.colCustVisits.HeaderText = "Visits";
            this.colCustVisits.Name = "colCustVisits";
            // 
            // colCustLastVisit
            // 
            this.colCustLastVisit.FillWeight = 11F;
            this.colCustLastVisit.HeaderText = "Last Visit";
            this.colCustLastVisit.Name = "colCustLastVisit";
            // 
            // colCustStatus
            // 
            this.colCustStatus.FillWeight = 8F;
            this.colCustStatus.HeaderText = "Status";
            this.colCustStatus.Name = "colCustStatus";
            // 
            // emptyCustomers
            // 
            this.emptyCustomers.ActionText = "Register Customer";
            this.emptyCustomers.BackColor = System.Drawing.Color.White;
            this.emptyCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyCustomers.IconGlyph = "\uE716";
            this.emptyCustomers.Location = new System.Drawing.Point(0, 0);
            this.emptyCustomers.Message = "Register customers to track purchase history and loyalty points.";
            this.emptyCustomers.Name = "emptyCustomers";
            this.emptyCustomers.Size = new System.Drawing.Size(912, 378);
            this.emptyCustomers.TabIndex = 1;
            this.emptyCustomers.Title = "No customers found";
            this.emptyCustomers.Visible = false;
            this.emptyCustomers.ActionClicked += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // paginationCustomers
            // 
            this.paginationCustomers.BackColor = System.Drawing.Color.Transparent;
            this.paginationCustomers.CurrentPage = 1;
            this.paginationCustomers.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paginationCustomers.Location = new System.Drawing.Point(16, 446);
            this.paginationCustomers.Name = "paginationCustomers";
            this.paginationCustomers.PageSize = 25;
            this.paginationCustomers.Size = new System.Drawing.Size(912, 44);
            this.paginationCustomers.TabIndex = 2;
            this.paginationCustomers.PageChanged += new System.EventHandler<etlc_rms.Controls.PageChangedEventArgs>(this.paginationCustomers_PageChanged);
            // 
            // tabPromotions
            // 
            this.tabPromotions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabPromotions.Controls.Add(this.pnlPromoCard);
            this.tabPromotions.Location = new System.Drawing.Point(4, 26);
            this.tabPromotions.Name = "tabPromotions";
            this.tabPromotions.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabPromotions.Size = new System.Drawing.Size(944, 518);
            this.tabPromotions.TabIndex = 1;
            this.tabPromotions.Text = "Promotions";
            // 
            // pnlPromoCard
            // 
            this.pnlPromoCard.BackColor = System.Drawing.Color.White;
            this.pnlPromoCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlPromoCard.BorderThickness = 1;
            this.pnlPromoCard.CardColor = System.Drawing.Color.White;
            this.pnlPromoCard.Controls.Add(this.dgvPromotions);
            this.pnlPromoCard.Controls.Add(this.pnlPromoToolbar);
            this.pnlPromoCard.CornerRadius = 8;
            this.pnlPromoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPromoCard.Location = new System.Drawing.Point(0, 12);
            this.pnlPromoCard.Name = "pnlPromoCard";
            this.pnlPromoCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlPromoCard.Size = new System.Drawing.Size(944, 506);
            this.pnlPromoCard.TabIndex = 0;
            // 
            // pnlPromoToolbar
            // 
            this.pnlPromoToolbar.Controls.Add(this.cmbPromoStatusFilter);
            this.pnlPromoToolbar.Controls.Add(this.searchPromotions);
            this.pnlPromoToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPromoToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlPromoToolbar.Name = "pnlPromoToolbar";
            this.pnlPromoToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlPromoToolbar.Size = new System.Drawing.Size(912, 52);
            this.pnlPromoToolbar.TabIndex = 0;
            // 
            // searchPromotions
            // 
            this.searchPromotions.Dock = System.Windows.Forms.DockStyle.Left;
            this.searchPromotions.Location = new System.Drawing.Point(0, 0);
            this.searchPromotions.Name = "searchPromotions";
            this.searchPromotions.PlaceholderText = "Search promotion code or name...";
            this.searchPromotions.Size = new System.Drawing.Size(280, 40);
            this.searchPromotions.TabIndex = 0;
            this.searchPromotions.SearchChanged += new System.EventHandler<string>(this.searchPromotions_SearchChanged);
            // 
            // cmbPromoStatusFilter
            // 
            this.cmbPromoStatusFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbPromoStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPromoStatusFilter.Items.AddRange(new object[] {
            "All Promotions",
            "Active Only",
            "Inactive Only"});
            this.cmbPromoStatusFilter.Location = new System.Drawing.Point(752, 0);
            this.cmbPromoStatusFilter.Name = "cmbPromoStatusFilter";
            this.cmbPromoStatusFilter.Size = new System.Drawing.Size(160, 25);
            this.cmbPromoStatusFilter.TabIndex = 1;
            this.cmbPromoStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbPromoStatusFilter_SelectedIndexChanged);
            // 
            // dgvPromotions
            // 
            this.dgvPromotions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPromotions.BackgroundColor = System.Drawing.Color.White;
            this.dgvPromotions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPromotions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPromotions.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvPromotions.ColumnHeadersHeight = 40;
            this.dgvPromotions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPromoCode,
            this.colPromoName,
            this.colPromoType,
            this.colPromoValue,
            this.colPromoMin,
            this.colPromoStart,
            this.colPromoEnd,
            this.colPromoStatus});
            this.dgvPromotions.DefaultCellStyle = rowStyle;
            this.dgvPromotions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPromotions.EnableHeadersVisualStyles = false;
            this.dgvPromotions.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvPromotions.Location = new System.Drawing.Point(16, 16);
            this.dgvPromotions.Name = "dgvPromotions";
            this.dgvPromotions.RowHeadersVisible = false;
            this.dgvPromotions.RowTemplate.Height = 40;
            this.dgvPromotions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPromotions.Size = new System.Drawing.Size(912, 474);
            this.dgvPromotions.TabIndex = 0;
            this.dgvPromotions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPromotions_CellDoubleClick);
            // 
            // colPromoCode
            // 
            this.colPromoCode.FillWeight = 12F;
            this.colPromoCode.HeaderText = "Code";
            this.colPromoCode.Name = "colPromoCode";
            // 
            // colPromoName
            // 
            this.colPromoName.FillWeight = 24F;
            this.colPromoName.HeaderText = "Name";
            this.colPromoName.Name = "colPromoName";
            // 
            // colPromoType
            // 
            this.colPromoType.FillWeight = 12F;
            this.colPromoType.HeaderText = "Type";
            this.colPromoType.Name = "colPromoType";
            // 
            // colPromoValue
            // 
            this.colPromoValue.DefaultCellStyle = numStyle;
            this.colPromoValue.FillWeight = 10F;
            this.colPromoValue.HeaderText = "Value";
            this.colPromoValue.Name = "colPromoValue";
            // 
            // colPromoMin
            // 
            this.colPromoMin.DefaultCellStyle = numStyle;
            this.colPromoMin.FillWeight = 12F;
            this.colPromoMin.HeaderText = "Min Purchase";
            this.colPromoMin.Name = "colPromoMin";
            // 
            // colPromoStart
            // 
            this.colPromoStart.FillWeight = 11F;
            this.colPromoStart.HeaderText = "Start";
            this.colPromoStart.Name = "colPromoStart";
            // 
            // colPromoEnd
            // 
            this.colPromoEnd.FillWeight = 11F;
            this.colPromoEnd.HeaderText = "End";
            this.colPromoEnd.Name = "colPromoEnd";
            // 
            // colPromoStatus
            // 
            this.colPromoStatus.FillWeight = 8F;
            this.colPromoStatus.HeaderText = "Status";
            this.colPromoStatus.Name = "colPromoStatus";
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(24, 16);
            this.loadingOverlay.Message = "Loading...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(952, 620);
            this.loadingOverlay.TabIndex = 2;
            this.loadingOverlay.Visible = false;
            // 
            // CrmView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.tabCrm);
            this.Controls.Add(this.pageHeader);
            this.Name = "CrmView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.tabCrm.ResumeLayout(false);
            this.tabCustomers.ResumeLayout(false);
            this.pnlCustCard.ResumeLayout(false);
            this.pnlCustGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlCustToolbar.ResumeLayout(false);
            this.pnlCustToolbar.PerformLayout();
            this.flpCustFilters.ResumeLayout(false);
            this.flpCustFilters.PerformLayout();
            this.flpCustActions.ResumeLayout(false);
            this.tabPromotions.ResumeLayout(false);
            this.pnlPromoCard.ResumeLayout(false);
            this.pnlPromoToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromotions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
