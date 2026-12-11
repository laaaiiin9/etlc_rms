namespace etlc_rms.Views.Shell
{
    partial class MainShellForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarHeader;
        private System.Windows.Forms.Button btnMenuToggle;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Panel pnlNavItems;
        private etlc_rms.Controls.SidebarButton btnNavDashboard;
        private etlc_rms.Controls.SidebarButton btnNavPos;
        private etlc_rms.Controls.SidebarButton btnNavCrm;
        private etlc_rms.Controls.SidebarButton btnNavProducts;
        private etlc_rms.Controls.SidebarButton btnNavInventory;
        private etlc_rms.Controls.SidebarButton btnNavPurchasing;
        private etlc_rms.Controls.SidebarButton btnNavDisbursement;
        private etlc_rms.Controls.SidebarButton btnNavReports;
        private etlc_rms.Controls.SidebarButton btnNavUsers;
        private etlc_rms.Controls.SidebarButton btnNavAuditLogs;
        private etlc_rms.Controls.SidebarButton btnNavSettings;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.FlowLayoutPanel flpTopRight;
        private etlc_rms.Controls.StatusBadge badgeSyncStatus;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private etlc_rms.Controls.RmsButton btnChangePassword;
        private etlc_rms.Controls.RmsButton btnSignOut;
        private System.Windows.Forms.Panel pnlTopDivider;
        private System.Windows.Forms.Panel pnlContent;
        private etlc_rms.Controls.ToastPanel toastPanel;
        private etlc_rms.Views.Shell.ModulePlaceholderView dashboardPlaceholder;
        private etlc_rms.Views.Pos.PosView posView;
        private etlc_rms.Views.Crm.CrmView crmView;
        private etlc_rms.Views.Inventory.ProductsView productsView;
        private etlc_rms.Views.Inventory.InventoryView inventoryView;
        private etlc_rms.Views.Purchasing.PurchasingView purchasingView;
        private etlc_rms.Views.Shell.ModulePlaceholderView disbursementPlaceholder;
        private etlc_rms.Views.Shell.ModulePlaceholderView reportsPlaceholder;
        private etlc_rms.Views.Users.UsersView usersView;
        private etlc_rms.Views.Audit.AuditLogsView auditLogsView;
        private etlc_rms.Views.Shell.ModulePlaceholderView settingsPlaceholder;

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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavItems = new System.Windows.Forms.Panel();
            this.btnNavSettings = new etlc_rms.Controls.SidebarButton();
            this.btnNavAuditLogs = new etlc_rms.Controls.SidebarButton();
            this.btnNavUsers = new etlc_rms.Controls.SidebarButton();
            this.btnNavReports = new etlc_rms.Controls.SidebarButton();
            this.btnNavDisbursement = new etlc_rms.Controls.SidebarButton();
            this.btnNavPurchasing = new etlc_rms.Controls.SidebarButton();
            this.btnNavInventory = new etlc_rms.Controls.SidebarButton();
            this.btnNavProducts = new etlc_rms.Controls.SidebarButton();
            this.btnNavCrm = new etlc_rms.Controls.SidebarButton();
            this.btnNavPos = new etlc_rms.Controls.SidebarButton();
            this.btnNavDashboard = new etlc_rms.Controls.SidebarButton();
            this.pnlSidebarHeader = new System.Windows.Forms.Panel();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.btnMenuToggle = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.toastPanel = new etlc_rms.Controls.ToastPanel();
            this.settingsPlaceholder = new etlc_rms.Views.Shell.ModulePlaceholderView();
            this.auditLogsView = new etlc_rms.Views.Audit.AuditLogsView();
            this.usersView = new etlc_rms.Views.Users.UsersView();
            this.reportsPlaceholder = new etlc_rms.Views.Shell.ModulePlaceholderView();
            this.disbursementPlaceholder = new etlc_rms.Views.Shell.ModulePlaceholderView();
            this.purchasingView = new etlc_rms.Views.Purchasing.PurchasingView();
            this.inventoryView = new etlc_rms.Views.Inventory.InventoryView();
            this.productsView = new etlc_rms.Views.Inventory.ProductsView();
            this.crmView = new etlc_rms.Views.Crm.CrmView();
            this.posView = new etlc_rms.Views.Pos.PosView();
            this.dashboardPlaceholder = new etlc_rms.Views.Shell.ModulePlaceholderView();
            this.pnlTopDivider = new System.Windows.Forms.Panel();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.flpTopRight = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSignOut = new etlc_rms.Controls.RmsButton();
            this.btnChangePassword = new etlc_rms.Controls.RmsButton();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.badgeSyncStatus = new etlc_rms.Controls.StatusBadge();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlNavItems.SuspendLayout();
            this.pnlSidebarHeader.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.flpTopRight.SuspendLayout();
            this.pnlUserInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.pnlSidebar.Controls.Add(this.pnlNavItems);
            this.pnlSidebar.Controls.Add(this.pnlSidebarHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlSidebarHeader
            // 
            this.pnlSidebarHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(11)))), ((int)(((byte)(19)))));
            this.pnlSidebarHeader.Controls.Add(this.lblBrandName);
            this.pnlSidebarHeader.Controls.Add(this.btnMenuToggle);
            this.pnlSidebarHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebarHeader.Name = "pnlSidebarHeader";
            this.pnlSidebarHeader.Size = new System.Drawing.Size(240, 60);
            this.pnlSidebarHeader.TabIndex = 0;
            // 
            // btnMenuToggle
            // 
            this.btnMenuToggle.AccessibleName = "Toggle navigation sidebar";
            this.btnMenuToggle.BackColor = System.Drawing.Color.Transparent;
            this.btnMenuToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuToggle.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnMenuToggle.FlatAppearance.BorderSize = 0;
            this.btnMenuToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuToggle.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuToggle.ForeColor = System.Drawing.Color.White;
            this.btnMenuToggle.Location = new System.Drawing.Point(0, 0);
            this.btnMenuToggle.Name = "btnMenuToggle";
            this.btnMenuToggle.Size = new System.Drawing.Size(64, 60);
            this.btnMenuToggle.TabIndex = 0;
            this.btnMenuToggle.Text = "\uE700";
            this.btnMenuToggle.UseVisualStyleBackColor = false;
            this.btnMenuToggle.Click += new System.EventHandler(this.btnMenuToggle_Click);
            // 
            // lblBrandName
            // 
            this.lblBrandName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(64, 0);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(176, 60);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "ETLC RMS";
            this.lblBrandName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlNavItems
            // 
            this.pnlNavItems.AutoScroll = true;
            this.pnlNavItems.Controls.Add(this.btnNavSettings);
            this.pnlNavItems.Controls.Add(this.btnNavAuditLogs);
            this.pnlNavItems.Controls.Add(this.btnNavUsers);
            this.pnlNavItems.Controls.Add(this.btnNavReports);
            this.pnlNavItems.Controls.Add(this.btnNavDisbursement);
            this.pnlNavItems.Controls.Add(this.btnNavPurchasing);
            this.pnlNavItems.Controls.Add(this.btnNavInventory);
            this.pnlNavItems.Controls.Add(this.btnNavProducts);
            this.pnlNavItems.Controls.Add(this.btnNavCrm);
            this.pnlNavItems.Controls.Add(this.btnNavPos);
            this.pnlNavItems.Controls.Add(this.btnNavDashboard);
            this.pnlNavItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavItems.Location = new System.Drawing.Point(0, 60);
            this.pnlNavItems.Name = "pnlNavItems";
            this.pnlNavItems.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.pnlNavItems.Size = new System.Drawing.Size(240, 660);
            this.pnlNavItems.TabIndex = 1;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.AccessibleName = "Dashboard";
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.IconGlyph = "\uE80F";
            this.btnNavDashboard.IsActive = false;
            this.btnNavDashboard.IsCollapsed = false;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 12);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(240, 44);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnNavPos
            // 
            this.btnNavPos.AccessibleName = "POS";
            this.btnNavPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavPos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavPos.ForeColor = System.Drawing.Color.White;
            this.btnNavPos.IconGlyph = "\uE7BF";
            this.btnNavPos.IsActive = false;
            this.btnNavPos.IsCollapsed = false;
            this.btnNavPos.Location = new System.Drawing.Point(0, 56);
            this.btnNavPos.Name = "btnNavPos";
            this.btnNavPos.Size = new System.Drawing.Size(240, 44);
            this.btnNavPos.TabIndex = 1;
            this.btnNavPos.Text = "POS";
            this.btnNavPos.Click += new System.EventHandler(this.btnNavPos_Click);
            // 
            // btnNavCrm
            // 
            this.btnNavCrm.AccessibleName = "CRM";
            this.btnNavCrm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavCrm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCrm.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavCrm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavCrm.ForeColor = System.Drawing.Color.White;
            this.btnNavCrm.IconGlyph = "\uE716";
            this.btnNavCrm.IsActive = false;
            this.btnNavCrm.IsCollapsed = false;
            this.btnNavCrm.Location = new System.Drawing.Point(0, 100);
            this.btnNavCrm.Name = "btnNavCrm";
            this.btnNavCrm.Size = new System.Drawing.Size(240, 44);
            this.btnNavCrm.TabIndex = 2;
            this.btnNavCrm.Text = "CRM";
            this.btnNavCrm.Click += new System.EventHandler(this.btnNavCrm_Click);
            // 
            // btnNavProducts
            // 
            this.btnNavProducts.AccessibleName = "Products";
            this.btnNavProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavProducts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavProducts.ForeColor = System.Drawing.Color.White;
            this.btnNavProducts.IconGlyph = "\uE719";
            this.btnNavProducts.IsActive = false;
            this.btnNavProducts.IsCollapsed = false;
            this.btnNavProducts.Location = new System.Drawing.Point(0, 144);
            this.btnNavProducts.Name = "btnNavProducts";
            this.btnNavProducts.Size = new System.Drawing.Size(240, 44);
            this.btnNavProducts.TabIndex = 3;
            this.btnNavProducts.Text = "Products";
            this.btnNavProducts.Click += new System.EventHandler(this.btnNavProducts_Click);
            // 
            // btnNavInventory
            // 
            this.btnNavInventory.AccessibleName = "Inventory";
            this.btnNavInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavInventory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavInventory.ForeColor = System.Drawing.Color.White;
            this.btnNavInventory.IconGlyph = "\uE7B8";
            this.btnNavInventory.IsActive = false;
            this.btnNavInventory.IsCollapsed = false;
            this.btnNavInventory.Location = new System.Drawing.Point(0, 144);
            this.btnNavInventory.Name = "btnNavInventory";
            this.btnNavInventory.Size = new System.Drawing.Size(240, 44);
            this.btnNavInventory.TabIndex = 3;
            this.btnNavInventory.Text = "Inventory";
            this.btnNavInventory.Click += new System.EventHandler(this.btnNavInventory_Click);
            // 
            // btnNavPurchasing
            // 
            this.btnNavPurchasing.AccessibleName = "Purchasing";
            this.btnNavPurchasing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavPurchasing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPurchasing.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavPurchasing.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavPurchasing.ForeColor = System.Drawing.Color.White;
            this.btnNavPurchasing.IconGlyph = "\uE8A5";
            this.btnNavPurchasing.IsActive = false;
            this.btnNavPurchasing.IsCollapsed = false;
            this.btnNavPurchasing.Location = new System.Drawing.Point(0, 188);
            this.btnNavPurchasing.Name = "btnNavPurchasing";
            this.btnNavPurchasing.Size = new System.Drawing.Size(240, 44);
            this.btnNavPurchasing.TabIndex = 4;
            this.btnNavPurchasing.Text = "Purchasing";
            this.btnNavPurchasing.Click += new System.EventHandler(this.btnNavPurchasing_Click);
            // 
            // btnNavDisbursement
            // 
            this.btnNavDisbursement.AccessibleName = "Disbursement";
            this.btnNavDisbursement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavDisbursement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDisbursement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDisbursement.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavDisbursement.ForeColor = System.Drawing.Color.White;
            this.btnNavDisbursement.IconGlyph = "\uE8C7";
            this.btnNavDisbursement.IsActive = false;
            this.btnNavDisbursement.IsCollapsed = false;
            this.btnNavDisbursement.Location = new System.Drawing.Point(0, 232);
            this.btnNavDisbursement.Name = "btnNavDisbursement";
            this.btnNavDisbursement.Size = new System.Drawing.Size(240, 44);
            this.btnNavDisbursement.TabIndex = 5;
            this.btnNavDisbursement.Text = "Disbursement";
            this.btnNavDisbursement.Click += new System.EventHandler(this.btnNavDisbursement_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.AccessibleName = "Reports";
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.IconGlyph = "\uE9F9";
            this.btnNavReports.IsActive = false;
            this.btnNavReports.IsCollapsed = false;
            this.btnNavReports.Location = new System.Drawing.Point(0, 276);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(240, 44);
            this.btnNavReports.TabIndex = 6;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.AccessibleName = "Users";
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavUsers.ForeColor = System.Drawing.Color.White;
            this.btnNavUsers.IconGlyph = "\uE7EF";
            this.btnNavUsers.IsActive = false;
            this.btnNavUsers.IsCollapsed = false;
            this.btnNavUsers.Location = new System.Drawing.Point(0, 320);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Size = new System.Drawing.Size(240, 44);
            this.btnNavUsers.TabIndex = 7;
            this.btnNavUsers.Text = "Users";
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // btnNavAuditLogs
            // 
            this.btnNavAuditLogs.AccessibleName = "Audit Logs";
            this.btnNavAuditLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavAuditLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAuditLogs.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavAuditLogs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavAuditLogs.ForeColor = System.Drawing.Color.White;
            this.btnNavAuditLogs.IconGlyph = "\uE81C";
            this.btnNavAuditLogs.IsActive = false;
            this.btnNavAuditLogs.IsCollapsed = false;
            this.btnNavAuditLogs.Location = new System.Drawing.Point(0, 364);
            this.btnNavAuditLogs.Name = "btnNavAuditLogs";
            this.btnNavAuditLogs.Size = new System.Drawing.Size(240, 44);
            this.btnNavAuditLogs.TabIndex = 8;
            this.btnNavAuditLogs.Text = "Audit Logs";
            this.btnNavAuditLogs.Click += new System.EventHandler(this.btnNavAuditLogs_Click);
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.AccessibleName = "Settings";
            this.btnNavSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.IconGlyph = "\uE713";
            this.btnNavSettings.IsActive = false;
            this.btnNavSettings.IsCollapsed = false;
            this.btnNavSettings.Location = new System.Drawing.Point(0, 364);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Size = new System.Drawing.Size(240, 44);
            this.btnNavSettings.TabIndex = 8;
            this.btnNavSettings.Text = "Settings";
            this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.pnlContent);
            this.pnlRight.Controls.Add(this.pnlTopDivider);
            this.pnlRight.Controls.Add(this.pnlTopBar);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(240, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(1040, 720);
            this.pnlRight.TabIndex = 1;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.flpTopRight);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Padding = new System.Windows.Forms.Padding(24, 0, 20, 0);
            this.pnlTopBar.Size = new System.Drawing.Size(1040, 60);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(280, 60);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpTopRight
            // 
            this.flpTopRight.AutoSize = true;
            this.flpTopRight.Controls.Add(this.btnSignOut);
            this.flpTopRight.Controls.Add(this.btnChangePassword);
            this.flpTopRight.Controls.Add(this.pnlUserInfo);
            this.flpTopRight.Controls.Add(this.badgeSyncStatus);
            this.flpTopRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpTopRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpTopRight.Location = new System.Drawing.Point(510, 0);
            this.flpTopRight.Name = "flpTopRight";
            this.flpTopRight.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.flpTopRight.Size = new System.Drawing.Size(510, 60);
            this.flpTopRight.TabIndex = 1;
            this.flpTopRight.WrapContents = false;
            // 
            // badgeSyncStatus
            // 
            this.badgeSyncStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.badgeSyncStatus.Location = new System.Drawing.Point(16, 17);
            this.badgeSyncStatus.Margin = new System.Windows.Forms.Padding(0, 7, 16, 0);
            this.badgeSyncStatus.Name = "badgeSyncStatus";
            this.badgeSyncStatus.Size = new System.Drawing.Size(88, 26);
            this.badgeSyncStatus.TabIndex = 3;
            this.badgeSyncStatus.Text = "Synced";
            this.badgeSyncStatus.Tone = etlc_rms.Controls.StatusBadgeTone.Success;
            // 
            // pnlUserInfo
            // 
            this.pnlUserInfo.Controls.Add(this.lblUserRole);
            this.pnlUserInfo.Controls.Add(this.lblUserName);
            this.pnlUserInfo.Location = new System.Drawing.Point(120, 10);
            this.pnlUserInfo.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlUserInfo.Name = "pnlUserInfo";
            this.pnlUserInfo.Size = new System.Drawing.Size(160, 40);
            this.pnlUserInfo.TabIndex = 2;
            // 
            // lblUserName
            // 
            this.lblUserName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblUserName.Location = new System.Drawing.Point(0, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(160, 20);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "User";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblUserRole.Location = new System.Drawing.Point(0, 20);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(160, 20);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Role";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.CornerRadius = 6;
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.Location = new System.Drawing.Point(292, 13);
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(0, 3, 8, 0);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(120, 34);
            this.btnChangePassword.TabIndex = 1;
            this.btnChangePassword.Text = "Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.CornerRadius = 6;
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.Location = new System.Drawing.Point(420, 13);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(90, 34);
            this.btnSignOut.TabIndex = 0;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Variant = etlc_rms.Controls.RmsButtonVariant.Ghost;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // pnlTopDivider
            // 
            this.pnlTopDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlTopDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopDivider.Location = new System.Drawing.Point(0, 60);
            this.pnlTopDivider.Name = "pnlTopDivider";
            this.pnlTopDivider.Size = new System.Drawing.Size(1040, 1);
            this.pnlTopDivider.TabIndex = 1;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.pnlContent.Controls.Add(this.toastPanel);
            this.pnlContent.Controls.Add(this.settingsPlaceholder);
            this.pnlContent.Controls.Add(this.auditLogsView);
            this.pnlContent.Controls.Add(this.usersView);
            this.pnlContent.Controls.Add(this.reportsPlaceholder);
            this.pnlContent.Controls.Add(this.disbursementPlaceholder);
            this.pnlContent.Controls.Add(this.purchasingView);
            this.pnlContent.Controls.Add(this.inventoryView);
            this.pnlContent.Controls.Add(this.productsView);
            this.pnlContent.Controls.Add(this.crmView);
            this.pnlContent.Controls.Add(this.posView);
            this.pnlContent.Controls.Add(this.dashboardPlaceholder);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 61);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1040, 659);
            this.pnlContent.TabIndex = 2;
            // 
            // toastPanel
            // 
            this.toastPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toastPanel.AutoHideMs = 4000;
            this.toastPanel.BackColor = System.Drawing.Color.Transparent;
            this.toastPanel.Location = new System.Drawing.Point(636, 16);
            this.toastPanel.Message = "Notification";
            this.toastPanel.Name = "toastPanel";
            this.toastPanel.Size = new System.Drawing.Size(380, 48);
            this.toastPanel.TabIndex = 9;
            this.toastPanel.Tone = etlc_rms.Controls.ToastTone.Info;
            this.toastPanel.Visible = false;
            // 
            // dashboardPlaceholder
            // 
            this.dashboardPlaceholder.DescriptionText = "Dashboard KPIs and charts will be delivered in Phase 7.";
            this.dashboardPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardPlaceholder.IconGlyph = "\uE80F";
            this.dashboardPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.dashboardPlaceholder.Name = "dashboardPlaceholder";
            this.dashboardPlaceholder.PageTitle = "Dashboard";
            this.dashboardPlaceholder.Size = new System.Drawing.Size(1040, 659);
            this.dashboardPlaceholder.Subtitle = "Store sales, stock alerts, and financial overview.";
            this.dashboardPlaceholder.TabIndex = 0;
            this.dashboardPlaceholder.Visible = false;
            // 
            // posView
            // 
            this.posView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.posView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.posView.Location = new System.Drawing.Point(0, 0);
            this.posView.Name = "posView";
            this.posView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.posView.Size = new System.Drawing.Size(1040, 659);
            this.posView.TabIndex = 1;
            this.posView.Visible = false;
            // 
            // crmView
            // 
            this.crmView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.crmView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crmView.Location = new System.Drawing.Point(0, 0);
            this.crmView.Name = "crmView";
            this.crmView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.crmView.Size = new System.Drawing.Size(1040, 659);
            this.crmView.TabIndex = 2;
            this.crmView.Visible = false;
            // 
            // productsView
            // 
            this.productsView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.productsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productsView.Location = new System.Drawing.Point(0, 0);
            this.productsView.Name = "productsView";
            this.productsView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.productsView.Size = new System.Drawing.Size(1040, 659);
            this.productsView.TabIndex = 10;
            this.productsView.Visible = false;
            // 
            // inventoryView
            // 
            this.inventoryView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.inventoryView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inventoryView.Location = new System.Drawing.Point(0, 0);
            this.inventoryView.Name = "inventoryView";
            this.inventoryView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.inventoryView.Size = new System.Drawing.Size(1040, 659);
            this.inventoryView.TabIndex = 3;
            this.inventoryView.Visible = false;
            // 
            // purchasingView
            // 
            this.purchasingView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.purchasingView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.purchasingView.Location = new System.Drawing.Point(0, 0);
            this.purchasingView.Name = "purchasingView";
            this.purchasingView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.purchasingView.Size = new System.Drawing.Size(1040, 659);
            this.purchasingView.TabIndex = 4;
            this.purchasingView.Visible = false;
            // 
            // disbursementPlaceholder
            // 
            this.disbursementPlaceholder.DescriptionText = "Supplier invoices, three-way matching, payments, and expenses will be delivered in Phase 6.";
            this.disbursementPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.disbursementPlaceholder.IconGlyph = "\uE8C7";
            this.disbursementPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.disbursementPlaceholder.Name = "disbursementPlaceholder";
            this.disbursementPlaceholder.PageTitle = "Disbursement";
            this.disbursementPlaceholder.Size = new System.Drawing.Size(1040, 659);
            this.disbursementPlaceholder.Subtitle = "Track payables, payments, and operational expenses.";
            this.disbursementPlaceholder.TabIndex = 5;
            this.disbursementPlaceholder.Visible = false;
            // 
            // reportsPlaceholder
            // 
            this.reportsPlaceholder.DescriptionText = "Sales, inventory, financial, and operational reports with PDF/CSV export will be delivered in Phase 7.";
            this.reportsPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportsPlaceholder.IconGlyph = "\uE9F9";
            this.reportsPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.reportsPlaceholder.Name = "reportsPlaceholder";
            this.reportsPlaceholder.PageTitle = "Reports";
            this.reportsPlaceholder.Size = new System.Drawing.Size(1040, 659);
            this.reportsPlaceholder.Subtitle = "Generate and export role-permitted reports.";
            this.reportsPlaceholder.TabIndex = 6;
            this.reportsPlaceholder.Visible = false;
            // 
            // usersView
            // 
            this.usersView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.usersView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usersView.Location = new System.Drawing.Point(0, 0);
            this.usersView.Name = "usersView";
            this.usersView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.usersView.Size = new System.Drawing.Size(1040, 659);
            this.usersView.TabIndex = 7;
            this.usersView.Visible = false;
            // 
            // auditLogsView
            // 
            this.auditLogsView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.auditLogsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.auditLogsView.Location = new System.Drawing.Point(0, 0);
            this.auditLogsView.Name = "auditLogsView";
            this.auditLogsView.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.auditLogsView.Size = new System.Drawing.Size(1040, 659);
            this.auditLogsView.TabIndex = 11;
            this.auditLogsView.Visible = false;
            // 
            // settingsPlaceholder
            // 
            this.settingsPlaceholder.DescriptionText = "Store profile, tax, loyalty, receipt, and cloud sync settings will be delivered in upcoming phases.";
            this.settingsPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPlaceholder.IconGlyph = "\uE713";
            this.settingsPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.settingsPlaceholder.Name = "settingsPlaceholder";
            this.settingsPlaceholder.PageTitle = "Settings";
            this.settingsPlaceholder.Size = new System.Drawing.Size(1040, 659);
            this.settingsPlaceholder.Subtitle = "Configure store profile, tax, loyalty, printer, and sync.";
            this.settingsPlaceholder.TabIndex = 8;
            this.settingsPlaceholder.Visible = false;
            // 
            // MainShellForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "MainShellForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ETLC RMS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlNavItems.ResumeLayout(false);
            this.pnlSidebarHeader.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.flpTopRight.ResumeLayout(false);
            this.pnlUserInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
