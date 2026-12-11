namespace etlc_rms.Views.Purchasing
{
    partial class PurchasingView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.RmsTabControl tabPurchasing;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.TabPage tabReceipts;
        private System.Windows.Forms.TabPage tabSuppliers;
        private etlc_rms.Controls.CardPanel pnlOrdersCard;
        private System.Windows.Forms.Panel pnlOrderFilterBar;
        private etlc_rms.Controls.SearchBox searchOrders;
        private System.Windows.Forms.ComboBox cmbPoStatusFilter;
        private System.Windows.Forms.FlowLayoutPanel flpOrderActions;
        private etlc_rms.Controls.RmsButton btnNewPo;
        private etlc_rms.Controls.RmsButton btnSubmitPo;
        private etlc_rms.Controls.RmsButton btnApprovePo;
        private etlc_rms.Controls.RmsButton btnRejectPo;
        private etlc_rms.Controls.RmsButton btnDownloadPdf;
        private etlc_rms.Controls.RmsButton btnMarkSent;
        private etlc_rms.Controls.RmsButton btnReceiveGoods;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoStatus;
        private etlc_rms.Controls.CardPanel pnlReceiptsCard;
        private System.Windows.Forms.Panel pnlReceiptToolbar;
        private etlc_rms.Controls.SearchBox searchReceipts;
        private System.Windows.Forms.DataGridView dgvReceipts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrPoNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrLines;
        private etlc_rms.Controls.CardPanel pnlSuppliersCard;
        private System.Windows.Forms.Panel pnlSupToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpSupFilters;
        private etlc_rms.Controls.SearchBox searchSuppliers;
        private System.Windows.Forms.ComboBox cmbSupStatusFilter;
        private System.Windows.Forms.CheckBox chkShowArchivedSuppliers;
        private System.Windows.Forms.FlowLayoutPanel flpSupActions;
        private etlc_rms.Controls.RmsButton btnAddSupplier;
        private etlc_rms.Controls.RmsButton btnEditSupplier;
        private etlc_rms.Controls.RmsButton btnArchiveSupplier;
        private etlc_rms.Controls.RmsButton btnRestoreSupplier;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupContact;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupTerms;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupStatus;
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
            this.tabPurchasing = new etlc_rms.Controls.RmsTabControl();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.pnlOrdersCard = new etlc_rms.Controls.CardPanel();
            this.pnlOrderFilterBar = new System.Windows.Forms.Panel();
            this.cmbPoStatusFilter = new System.Windows.Forms.ComboBox();
            this.searchOrders = new etlc_rms.Controls.SearchBox();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.colPoNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flpOrderActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReceiveGoods = new etlc_rms.Controls.RmsButton();
            this.btnMarkSent = new etlc_rms.Controls.RmsButton();
            this.btnDownloadPdf = new etlc_rms.Controls.RmsButton();
            this.btnRejectPo = new etlc_rms.Controls.RmsButton();
            this.btnApprovePo = new etlc_rms.Controls.RmsButton();
            this.btnSubmitPo = new etlc_rms.Controls.RmsButton();
            this.btnNewPo = new etlc_rms.Controls.RmsButton();
            this.tabReceipts = new System.Windows.Forms.TabPage();
            this.pnlReceiptsCard = new etlc_rms.Controls.CardPanel();
            this.pnlReceiptToolbar = new System.Windows.Forms.Panel();
            this.searchReceipts = new etlc_rms.Controls.SearchBox();
            this.dgvReceipts = new System.Windows.Forms.DataGridView();
            this.colGrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrPoNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrLines = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabSuppliers = new System.Windows.Forms.TabPage();
            this.pnlSuppliersCard = new etlc_rms.Controls.CardPanel();
            this.pnlSupToolbar = new System.Windows.Forms.Panel();
            this.flpSupFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.searchSuppliers = new etlc_rms.Controls.SearchBox();
            this.cmbSupStatusFilter = new System.Windows.Forms.ComboBox();
            this.chkShowArchivedSuppliers = new System.Windows.Forms.CheckBox();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.colSupCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupTerms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flpSupActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEditSupplier = new etlc_rms.Controls.RmsButton();
            this.btnArchiveSupplier = new etlc_rms.Controls.RmsButton();
            this.btnRestoreSupplier = new etlc_rms.Controls.RmsButton();
            this.btnAddSupplier = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.tabPurchasing.SuspendLayout();
            this.tabOrders.SuspendLayout();
            this.pnlOrdersCard.SuspendLayout();
            this.pnlOrderFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.flpOrderActions.SuspendLayout();
            this.tabReceipts.SuspendLayout();
            this.pnlReceiptsCard.SuspendLayout();
            this.pnlReceiptToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).BeginInit();
            this.tabSuppliers.SuspendLayout();
            this.pnlSuppliersCard.SuspendLayout();
            this.pnlSupToolbar.SuspendLayout();
            this.flpSupFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.flpSupActions.SuspendLayout();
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
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(952, 72);
            this.pageHeader.Subtitle = "Create and approve purchase orders, generate PDFs, receive goods, and manage suppliers.";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Purchasing";
            // 
            // tabPurchasing
            // 
            this.tabPurchasing.Controls.Add(this.tabOrders);
            this.tabPurchasing.Controls.Add(this.tabReceipts);
            this.tabPurchasing.Controls.Add(this.tabSuppliers);
            this.tabPurchasing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPurchasing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPurchasing.Location = new System.Drawing.Point(24, 88);
            this.tabPurchasing.Name = "tabPurchasing";
            this.tabPurchasing.SelectedIndex = 0;
            this.tabPurchasing.Size = new System.Drawing.Size(952, 548);
            this.tabPurchasing.TabIndex = 1;
            // 
            // tabOrders
            // 
            this.tabOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabOrders.Controls.Add(this.pnlOrdersCard);
            this.tabOrders.Location = new System.Drawing.Point(4, 26);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabOrders.Size = new System.Drawing.Size(944, 518);
            this.tabOrders.TabIndex = 0;
            this.tabOrders.Text = "Purchase Orders";
            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlOrdersCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlOrdersCard.BorderThickness = 1;
            this.pnlOrdersCard.CardColor = System.Drawing.Color.White;
            this.pnlOrdersCard.Controls.Add(this.dgvOrders);
            this.pnlOrdersCard.Controls.Add(this.pnlOrderFilterBar);
            this.pnlOrdersCard.Controls.Add(this.flpOrderActions);
            this.pnlOrdersCard.CornerRadius = 8;
            this.pnlOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrdersCard.Location = new System.Drawing.Point(0, 12);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            this.pnlOrdersCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlOrdersCard.Size = new System.Drawing.Size(944, 506);
            this.pnlOrdersCard.TabIndex = 0;
            // 
            // pnlOrderFilterBar
            // 
            this.pnlOrderFilterBar.Controls.Add(this.cmbPoStatusFilter);
            this.pnlOrderFilterBar.Controls.Add(this.searchOrders);
            this.pnlOrderFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderFilterBar.Location = new System.Drawing.Point(16, 66);
            this.pnlOrderFilterBar.Name = "pnlOrderFilterBar";
            this.pnlOrderFilterBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlOrderFilterBar.Size = new System.Drawing.Size(912, 50);
            this.pnlOrderFilterBar.TabIndex = 1;
            // 
            // searchOrders
            // 
            this.searchOrders.Dock = System.Windows.Forms.DockStyle.Left;
            this.searchOrders.Location = new System.Drawing.Point(0, 0);
            this.searchOrders.Name = "searchOrders";
            this.searchOrders.PlaceholderText = "Search PO # or supplier...";
            this.searchOrders.Size = new System.Drawing.Size(280, 40);
            this.searchOrders.TabIndex = 0;
            this.searchOrders.SearchChanged += new System.EventHandler<string>(this.searchOrders_SearchChanged);
            // 
            // cmbPoStatusFilter
            // 
            this.cmbPoStatusFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbPoStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPoStatusFilter.Items.AddRange(new object[] {
            "All Status",
            "Draft",
            "Submitted",
            "Approved",
            "Rejected",
            "Sent",
            "PartiallyReceived",
            "Received",
            "Closed"});
            this.cmbPoStatusFilter.Location = new System.Drawing.Point(732, 0);
            this.cmbPoStatusFilter.Name = "cmbPoStatusFilter";
            this.cmbPoStatusFilter.Size = new System.Drawing.Size(180, 25);
            this.cmbPoStatusFilter.TabIndex = 1;
            this.cmbPoStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbPoStatusFilter_SelectedIndexChanged);
            // 
            // flpOrderActions
            // 
            this.flpOrderActions.Controls.Add(this.btnNewPo);
            this.flpOrderActions.Controls.Add(this.btnSubmitPo);
            this.flpOrderActions.Controls.Add(this.btnApprovePo);
            this.flpOrderActions.Controls.Add(this.btnRejectPo);
            this.flpOrderActions.Controls.Add(this.btnDownloadPdf);
            this.flpOrderActions.Controls.Add(this.btnMarkSent);
            this.flpOrderActions.Controls.Add(this.btnReceiveGoods);
            this.flpOrderActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpOrderActions.Location = new System.Drawing.Point(16, 16);
            this.flpOrderActions.Name = "flpOrderActions";
            this.flpOrderActions.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.flpOrderActions.Size = new System.Drawing.Size(912, 50);
            this.flpOrderActions.TabIndex = 0;
            // 
            // btnNewPo
            // 
            this.btnNewPo.CornerRadius = 6;
            this.btnNewPo.Location = new System.Drawing.Point(3, 3);
            this.btnNewPo.Name = "btnNewPo";
            this.btnNewPo.Size = new System.Drawing.Size(108, 36);
            this.btnNewPo.TabIndex = 0;
            this.btnNewPo.Text = "+ New PO";
            this.btnNewPo.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnNewPo.Click += new System.EventHandler(this.btnNewPo_Click);
            // 
            // btnSubmitPo
            // 
            this.btnSubmitPo.CornerRadius = 6;
            this.btnSubmitPo.Enabled = false;
            this.btnSubmitPo.Location = new System.Drawing.Point(117, 3);
            this.btnSubmitPo.Name = "btnSubmitPo";
            this.btnSubmitPo.Size = new System.Drawing.Size(84, 36);
            this.btnSubmitPo.TabIndex = 1;
            this.btnSubmitPo.Text = "Submit";
            this.btnSubmitPo.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnSubmitPo.Click += new System.EventHandler(this.btnSubmitPo_Click);
            // 
            // btnApprovePo
            // 
            this.btnApprovePo.CornerRadius = 6;
            this.btnApprovePo.Enabled = false;
            this.btnApprovePo.Location = new System.Drawing.Point(207, 3);
            this.btnApprovePo.Name = "btnApprovePo";
            this.btnApprovePo.Size = new System.Drawing.Size(88, 36);
            this.btnApprovePo.TabIndex = 2;
            this.btnApprovePo.Text = "Approve";
            this.btnApprovePo.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnApprovePo.Click += new System.EventHandler(this.btnApprovePo_Click);
            // 
            // btnRejectPo
            // 
            this.btnRejectPo.CornerRadius = 6;
            this.btnRejectPo.Enabled = false;
            this.btnRejectPo.Location = new System.Drawing.Point(301, 3);
            this.btnRejectPo.Name = "btnRejectPo";
            this.btnRejectPo.Size = new System.Drawing.Size(78, 36);
            this.btnRejectPo.TabIndex = 3;
            this.btnRejectPo.Text = "Reject";
            this.btnRejectPo.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnRejectPo.Click += new System.EventHandler(this.btnRejectPo_Click);
            // 
            // btnDownloadPdf
            // 
            this.btnDownloadPdf.CornerRadius = 6;
            this.btnDownloadPdf.Enabled = false;
            this.btnDownloadPdf.Location = new System.Drawing.Point(385, 3);
            this.btnDownloadPdf.Name = "btnDownloadPdf";
            this.btnDownloadPdf.Size = new System.Drawing.Size(82, 36);
            this.btnDownloadPdf.TabIndex = 4;
            this.btnDownloadPdf.Text = "PDF";
            this.btnDownloadPdf.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnDownloadPdf.Click += new System.EventHandler(this.btnDownloadPdf_Click);
            // 
            // btnMarkSent
            // 
            this.btnMarkSent.CornerRadius = 6;
            this.btnMarkSent.Enabled = false;
            this.btnMarkSent.Location = new System.Drawing.Point(473, 3);
            this.btnMarkSent.Name = "btnMarkSent";
            this.btnMarkSent.Size = new System.Drawing.Size(96, 36);
            this.btnMarkSent.TabIndex = 5;
            this.btnMarkSent.Text = "Mark Sent";
            this.btnMarkSent.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnMarkSent.Click += new System.EventHandler(this.btnMarkSent_Click);
            // 
            // btnReceiveGoods
            // 
            this.btnReceiveGoods.CornerRadius = 6;
            this.btnReceiveGoods.Enabled = false;
            this.btnReceiveGoods.Location = new System.Drawing.Point(575, 3);
            this.btnReceiveGoods.Name = "btnReceiveGoods";
            this.btnReceiveGoods.Size = new System.Drawing.Size(120, 36);
            this.btnReceiveGoods.TabIndex = 6;
            this.btnReceiveGoods.Text = "Receive Goods";
            this.btnReceiveGoods.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnReceiveGoods.Click += new System.EventHandler(this.btnReceiveGoods_Click);
            // 
            // dgvOrders
            // 
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvOrders.ColumnHeadersHeight = 40;
            this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPoNo,
            this.colPoSupplier,
            this.colPoDate,
            this.colPoItems,
            this.colPoTotal,
            this.colPoStatus});
            this.dgvOrders.DefaultCellStyle = rowStyle;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvOrders.Location = new System.Drawing.Point(16, 66);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowTemplate.Height = 40;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(912, 424);
            this.dgvOrders.TabIndex = 1;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
            this.dgvOrders.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellDoubleClick);
            // 
            // colPoNo
            // 
            this.colPoNo.FillWeight = 16F;
            this.colPoNo.HeaderText = "PO #";
            this.colPoNo.Name = "colPoNo";
            // 
            // colPoSupplier
            // 
            this.colPoSupplier.FillWeight = 28F;
            this.colPoSupplier.HeaderText = "Supplier";
            this.colPoSupplier.Name = "colPoSupplier";
            // 
            // colPoDate
            // 
            this.colPoDate.FillWeight = 14F;
            this.colPoDate.HeaderText = "Order Date";
            this.colPoDate.Name = "colPoDate";
            // 
            // colPoItems
            // 
            this.colPoItems.DefaultCellStyle = numStyle;
            this.colPoItems.FillWeight = 10F;
            this.colPoItems.HeaderText = "Items";
            this.colPoItems.Name = "colPoItems";
            // 
            // colPoTotal
            // 
            this.colPoTotal.DefaultCellStyle = numStyle;
            this.colPoTotal.FillWeight = 16F;
            this.colPoTotal.HeaderText = "Total";
            this.colPoTotal.Name = "colPoTotal";
            // 
            // colPoStatus
            // 
            this.colPoStatus.FillWeight = 16F;
            this.colPoStatus.HeaderText = "Status";
            this.colPoStatus.Name = "colPoStatus";
            // 
            // tabReceipts
            // 
            this.tabReceipts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabReceipts.Controls.Add(this.pnlReceiptsCard);
            this.tabReceipts.Location = new System.Drawing.Point(4, 26);
            this.tabReceipts.Name = "tabReceipts";
            this.tabReceipts.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabReceipts.Size = new System.Drawing.Size(944, 518);
            this.tabReceipts.TabIndex = 1;
            this.tabReceipts.Text = "Goods Receipts";
            // 
            // pnlReceiptsCard
            // 
            this.pnlReceiptsCard.BackColor = System.Drawing.Color.White;
            this.pnlReceiptsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlReceiptsCard.BorderThickness = 1;
            this.pnlReceiptsCard.CardColor = System.Drawing.Color.White;
            this.pnlReceiptsCard.Controls.Add(this.dgvReceipts);
            this.pnlReceiptsCard.Controls.Add(this.pnlReceiptToolbar);
            this.pnlReceiptsCard.CornerRadius = 8;
            this.pnlReceiptsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReceiptsCard.Location = new System.Drawing.Point(0, 12);
            this.pnlReceiptsCard.Name = "pnlReceiptsCard";
            this.pnlReceiptsCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlReceiptsCard.Size = new System.Drawing.Size(944, 506);
            this.pnlReceiptsCard.TabIndex = 0;
            // 
            // pnlReceiptToolbar
            // 
            this.pnlReceiptToolbar.Controls.Add(this.searchReceipts);
            this.pnlReceiptToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReceiptToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlReceiptToolbar.Name = "pnlReceiptToolbar";
            this.pnlReceiptToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlReceiptToolbar.Size = new System.Drawing.Size(912, 52);
            this.pnlReceiptToolbar.TabIndex = 0;
            // 
            // searchReceipts
            // 
            this.searchReceipts.Dock = System.Windows.Forms.DockStyle.Left;
            this.searchReceipts.Location = new System.Drawing.Point(0, 0);
            this.searchReceipts.Name = "searchReceipts";
            this.searchReceipts.PlaceholderText = "Search receipt #, PO #, supplier, delivery note...";
            this.searchReceipts.Size = new System.Drawing.Size(340, 40);
            this.searchReceipts.TabIndex = 0;
            this.searchReceipts.SearchChanged += new System.EventHandler<string>(this.searchReceipts_SearchChanged);
            // 
            // dgvReceipts
            // 
            this.dgvReceipts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReceipts.BackgroundColor = System.Drawing.Color.White;
            this.dgvReceipts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReceipts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReceipts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvReceipts.ColumnHeadersHeight = 40;
            this.dgvReceipts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGrNo,
            this.colGrPoNo,
            this.colGrSupplier,
            this.colGrDate,
            this.colGrNote,
            this.colGrLines});
            this.dgvReceipts.DefaultCellStyle = rowStyle;
            this.dgvReceipts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReceipts.EnableHeadersVisualStyles = false;
            this.dgvReceipts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvReceipts.Location = new System.Drawing.Point(16, 16);
            this.dgvReceipts.Name = "dgvReceipts";
            this.dgvReceipts.RowHeadersVisible = false;
            this.dgvReceipts.RowTemplate.Height = 40;
            this.dgvReceipts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReceipts.Size = new System.Drawing.Size(912, 474);
            this.dgvReceipts.TabIndex = 0;
            this.dgvReceipts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReceipts_CellDoubleClick);
            // 
            // colGrNo
            // 
            this.colGrNo.FillWeight = 16F;
            this.colGrNo.HeaderText = "Receipt #";
            this.colGrNo.Name = "colGrNo";
            // 
            // colGrPoNo
            // 
            this.colGrPoNo.FillWeight = 16F;
            this.colGrPoNo.HeaderText = "PO #";
            this.colGrPoNo.Name = "colGrPoNo";
            // 
            // colGrSupplier
            // 
            this.colGrSupplier.FillWeight = 26F;
            this.colGrSupplier.HeaderText = "Supplier";
            this.colGrSupplier.Name = "colGrSupplier";
            // 
            // colGrDate
            // 
            this.colGrDate.FillWeight = 18F;
            this.colGrDate.HeaderText = "Received Date";
            this.colGrDate.Name = "colGrDate";
            // 
            // colGrNote
            // 
            this.colGrNote.FillWeight = 14F;
            this.colGrNote.HeaderText = "Delivery Note";
            this.colGrNote.Name = "colGrNote";
            // 
            // colGrLines
            // 
            this.colGrLines.DefaultCellStyle = numStyle;
            this.colGrLines.FillWeight = 10F;
            this.colGrLines.HeaderText = "Lines";
            this.colGrLines.Name = "colGrLines";
            // 
            // tabSuppliers
            // 
            this.tabSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabSuppliers.Controls.Add(this.pnlSuppliersCard);
            this.tabSuppliers.Location = new System.Drawing.Point(4, 26);
            this.tabSuppliers.Name = "tabSuppliers";
            this.tabSuppliers.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabSuppliers.Size = new System.Drawing.Size(944, 518);
            this.tabSuppliers.TabIndex = 2;
            this.tabSuppliers.Text = "Suppliers";
            // 
            // pnlSuppliersCard
            // 
            this.pnlSuppliersCard.BackColor = System.Drawing.Color.White;
            this.pnlSuppliersCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlSuppliersCard.BorderThickness = 1;
            this.pnlSuppliersCard.CardColor = System.Drawing.Color.White;
            this.pnlSuppliersCard.Controls.Add(this.dgvSuppliers);
            this.pnlSuppliersCard.Controls.Add(this.pnlSupToolbar);
            this.pnlSuppliersCard.CornerRadius = 8;
            this.pnlSuppliersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSuppliersCard.Location = new System.Drawing.Point(0, 12);
            this.pnlSuppliersCard.Name = "pnlSuppliersCard";
            this.pnlSuppliersCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSuppliersCard.Size = new System.Drawing.Size(944, 506);
            this.pnlSuppliersCard.TabIndex = 0;
            // 
            // pnlSupToolbar
            // 
            this.pnlSupToolbar.Controls.Add(this.flpSupActions);
            this.pnlSupToolbar.Controls.Add(this.flpSupFilters);
            this.pnlSupToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSupToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlSupToolbar.Name = "pnlSupToolbar";
            this.pnlSupToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlSupToolbar.Size = new System.Drawing.Size(912, 52);
            this.pnlSupToolbar.TabIndex = 0;
            // 
            // flpSupFilters
            // 
            this.flpSupFilters.AutoSize = true;
            this.flpSupFilters.Controls.Add(this.searchSuppliers);
            this.flpSupFilters.Controls.Add(this.cmbSupStatusFilter);
            this.flpSupFilters.Controls.Add(this.chkShowArchivedSuppliers);
            this.flpSupFilters.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpSupFilters.Location = new System.Drawing.Point(0, 0);
            this.flpSupFilters.Name = "flpSupFilters";
            this.flpSupFilters.Size = new System.Drawing.Size(440, 40);
            this.flpSupFilters.TabIndex = 0;
            this.flpSupFilters.WrapContents = false;
            // 
            // searchSuppliers
            // 
            this.searchSuppliers.Location = new System.Drawing.Point(0, 0);
            this.searchSuppliers.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.searchSuppliers.Name = "searchSuppliers";
            this.searchSuppliers.PlaceholderText = "Search code, name, contact...";
            this.searchSuppliers.Size = new System.Drawing.Size(210, 40);
            this.searchSuppliers.TabIndex = 0;
            this.searchSuppliers.SearchChanged += new System.EventHandler<string>(this.searchSuppliers_SearchChanged);
            // 
            // cmbSupStatusFilter
            // 
            this.cmbSupStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSupStatusFilter.Items.AddRange(new object[] {
            "All Status",
            "Active Only",
            "Inactive Only"});
            this.cmbSupStatusFilter.Location = new System.Drawing.Point(218, 6);
            this.cmbSupStatusFilter.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.cmbSupStatusFilter.Name = "cmbSupStatusFilter";
            this.cmbSupStatusFilter.Size = new System.Drawing.Size(112, 25);
            this.cmbSupStatusFilter.TabIndex = 1;
            this.cmbSupStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbSupStatusFilter_SelectedIndexChanged);
            // 
            // chkShowArchivedSuppliers
            // 
            this.chkShowArchivedSuppliers.AutoSize = true;
            this.chkShowArchivedSuppliers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowArchivedSuppliers.Location = new System.Drawing.Point(338, 9);
            this.chkShowArchivedSuppliers.Margin = new System.Windows.Forms.Padding(0, 9, 4, 0);
            this.chkShowArchivedSuppliers.Name = "chkShowArchivedSuppliers";
            this.chkShowArchivedSuppliers.Size = new System.Drawing.Size(108, 22);
            this.chkShowArchivedSuppliers.TabIndex = 2;
            this.chkShowArchivedSuppliers.Text = "Show Archived";
            this.chkShowArchivedSuppliers.CheckedChanged += new System.EventHandler(this.chkShowArchivedSuppliers_CheckedChanged);
            // 
            // flpSupActions
            // 
            this.flpSupActions.AutoSize = true;
            this.flpSupActions.Controls.Add(this.btnRestoreSupplier);
            this.flpSupActions.Controls.Add(this.btnArchiveSupplier);
            this.flpSupActions.Controls.Add(this.btnEditSupplier);
            this.flpSupActions.Controls.Add(this.btnAddSupplier);
            this.flpSupActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpSupActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpSupActions.Location = new System.Drawing.Point(512, 0);
            this.flpSupActions.Name = "flpSupActions";
            this.flpSupActions.Size = new System.Drawing.Size(400, 40);
            this.flpSupActions.TabIndex = 1;
            this.flpSupActions.WrapContents = false;
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.CornerRadius = 6;
            this.btnAddSupplier.Location = new System.Drawing.Point(3, 3);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(124, 36);
            this.btnAddSupplier.TabIndex = 0;
            this.btnAddSupplier.Text = "+ Add Supplier";
            this.btnAddSupplier.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // btnEditSupplier
            // 
            this.btnEditSupplier.CornerRadius = 6;
            this.btnEditSupplier.Enabled = false;
            this.btnEditSupplier.Location = new System.Drawing.Point(133, 3);
            this.btnEditSupplier.Name = "btnEditSupplier";
            this.btnEditSupplier.Size = new System.Drawing.Size(84, 36);
            this.btnEditSupplier.TabIndex = 1;
            this.btnEditSupplier.Text = "Edit";
            this.btnEditSupplier.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnEditSupplier.Click += new System.EventHandler(this.btnEditSupplier_Click);
            // 
            // btnArchiveSupplier
            // 
            this.btnArchiveSupplier.CornerRadius = 6;
            this.btnArchiveSupplier.Enabled = false;
            this.btnArchiveSupplier.Location = new System.Drawing.Point(223, 3);
            this.btnArchiveSupplier.Name = "btnArchiveSupplier";
            this.btnArchiveSupplier.Size = new System.Drawing.Size(88, 36);
            this.btnArchiveSupplier.TabIndex = 2;
            this.btnArchiveSupplier.Text = "Archive";
            this.btnArchiveSupplier.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnArchiveSupplier.Click += new System.EventHandler(this.btnArchiveSupplier_Click);
            // 
            // btnRestoreSupplier
            // 
            this.btnRestoreSupplier.CornerRadius = 6;
            this.btnRestoreSupplier.Enabled = false;
            this.btnRestoreSupplier.Location = new System.Drawing.Point(0, 3);
            this.btnRestoreSupplier.Name = "btnRestoreSupplier";
            this.btnRestoreSupplier.Size = new System.Drawing.Size(80, 36);
            this.btnRestoreSupplier.TabIndex = 3;
            this.btnRestoreSupplier.Text = "Restore";
            this.btnRestoreSupplier.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnRestoreSupplier.Click += new System.EventHandler(this.btnRestoreSupplier_Click);
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuppliers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSuppliers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSuppliers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvSuppliers.ColumnHeadersHeight = 40;
            this.dgvSuppliers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSupCode,
            this.colSupName,
            this.colSupContact,
            this.colSupPhone,
            this.colSupTerms,
            this.colSupStatus});
            this.dgvSuppliers.DefaultCellStyle = rowStyle;
            this.dgvSuppliers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuppliers.EnableHeadersVisualStyles = false;
            this.dgvSuppliers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvSuppliers.Location = new System.Drawing.Point(16, 66);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.RowHeadersVisible = false;
            this.dgvSuppliers.RowTemplate.Height = 40;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.Size = new System.Drawing.Size(912, 424);
            this.dgvSuppliers.TabIndex = 1;
            this.dgvSuppliers.SelectionChanged += new System.EventHandler(this.dgvSuppliers_SelectionChanged);
            this.dgvSuppliers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuppliers_CellDoubleClick);
            // 
            // colSupCode
            // 
            this.colSupCode.FillWeight = 14F;
            this.colSupCode.HeaderText = "Code";
            this.colSupCode.Name = "colSupCode";
            // 
            // colSupName
            // 
            this.colSupName.FillWeight = 28F;
            this.colSupName.HeaderText = "Supplier Name";
            this.colSupName.Name = "colSupName";
            // 
            // colSupContact
            // 
            this.colSupContact.FillWeight = 20F;
            this.colSupContact.HeaderText = "Contact";
            this.colSupContact.Name = "colSupContact";
            // 
            // colSupPhone
            // 
            this.colSupPhone.FillWeight = 16F;
            this.colSupPhone.HeaderText = "Phone";
            this.colSupPhone.Name = "colSupPhone";
            // 
            // colSupTerms
            // 
            this.colSupTerms.FillWeight = 12F;
            this.colSupTerms.HeaderText = "Terms";
            this.colSupTerms.Name = "colSupTerms";
            // 
            // colSupStatus
            // 
            this.colSupStatus.FillWeight = 10F;
            this.colSupStatus.HeaderText = "Status";
            this.colSupStatus.Name = "colSupStatus";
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
            // PurchasingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.tabPurchasing);
            this.Controls.Add(this.pageHeader);
            this.Name = "PurchasingView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.tabPurchasing.ResumeLayout(false);
            this.tabOrders.ResumeLayout(false);
            this.pnlOrdersCard.ResumeLayout(false);
            this.pnlOrderFilterBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.flpOrderActions.ResumeLayout(false);
            this.tabReceipts.ResumeLayout(false);
            this.pnlReceiptsCard.ResumeLayout(false);
            this.pnlReceiptToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).EndInit();
            this.tabSuppliers.ResumeLayout(false);
            this.pnlSuppliersCard.ResumeLayout(false);
            this.pnlSupToolbar.ResumeLayout(false);
            this.pnlSupToolbar.PerformLayout();
            this.flpSupFilters.ResumeLayout(false);
            this.flpSupFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.flpSupActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
