namespace etlc_rms.Views.Users
{
    partial class UsersView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.RmsTabControl tabUsers;
        private System.Windows.Forms.TabPage tabEmployees;
        private System.Windows.Forms.TabPage tabRoles;
        private etlc_rms.Controls.CardPanel pnlEmployeesCard;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpUserFilters;
        private etlc_rms.Controls.SearchBox searchUsers;
        private System.Windows.Forms.ComboBox cmbUserStatusFilter;
        private System.Windows.Forms.CheckBox chkShowArchivedUsers;
        private System.Windows.Forms.FlowLayoutPanel flpEmployeeActions;
        private etlc_rms.Controls.RmsButton btnAddUser;
        private etlc_rms.Controls.RmsButton btnEditUser;
        private etlc_rms.Controls.RmsButton btnResetPassword;
        private etlc_rms.Controls.RmsButton btnToggleActive;
        private etlc_rms.Controls.RmsButton btnArchiveUser;
        private etlc_rms.Controls.RmsButton btnRestoreUser;
        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastLogin;
        private etlc_rms.Controls.EmptyState emptyStateUsers;
        private etlc_rms.Controls.PaginationBar paginationBar;
        private System.Windows.Forms.SplitContainer splitRoles;
        private etlc_rms.Controls.CardPanel pnlRoleListCard;
        private System.Windows.Forms.Label lblRolesHeading;
        private System.Windows.Forms.ListBox lstRoles;
        private etlc_rms.Controls.CardPanel pnlPermissionsCard;
        private System.Windows.Forms.Panel pnlRoleHeader;
        private System.Windows.Forms.Label lblRoleTitle;
        private System.Windows.Forms.Label lblRoleDesc;
        private etlc_rms.Controls.RmsButton btnSavePermissions;
        private System.Windows.Forms.CheckedListBox clbPermissions;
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
            this.tabUsers = new etlc_rms.Controls.RmsTabControl();
            this.tabEmployees = new System.Windows.Forms.TabPage();
            this.pnlEmployeesCard = new etlc_rms.Controls.CardPanel();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.emptyStateUsers = new etlc_rms.Controls.EmptyState();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastLogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paginationBar = new etlc_rms.Controls.PaginationBar();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.flpUserFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.searchUsers = new etlc_rms.Controls.SearchBox();
            this.cmbUserStatusFilter = new System.Windows.Forms.ComboBox();
            this.chkShowArchivedUsers = new System.Windows.Forms.CheckBox();
            this.flpEmployeeActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRestoreUser = new etlc_rms.Controls.RmsButton();
            this.btnArchiveUser = new etlc_rms.Controls.RmsButton();
            this.btnToggleActive = new etlc_rms.Controls.RmsButton();
            this.btnResetPassword = new etlc_rms.Controls.RmsButton();
            this.btnEditUser = new etlc_rms.Controls.RmsButton();
            this.btnAddUser = new etlc_rms.Controls.RmsButton();
            this.tabRoles = new System.Windows.Forms.TabPage();
            this.splitRoles = new System.Windows.Forms.SplitContainer();
            this.pnlRoleListCard = new etlc_rms.Controls.CardPanel();
            this.lstRoles = new System.Windows.Forms.ListBox();
            this.lblRolesHeading = new System.Windows.Forms.Label();
            this.pnlPermissionsCard = new etlc_rms.Controls.CardPanel();
            this.clbPermissions = new System.Windows.Forms.CheckedListBox();
            this.pnlRoleHeader = new System.Windows.Forms.Panel();
            this.btnSavePermissions = new etlc_rms.Controls.RmsButton();
            this.lblRoleDesc = new System.Windows.Forms.Label();
            this.lblRoleTitle = new System.Windows.Forms.Label();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.tabUsers.SuspendLayout();
            this.tabEmployees.SuspendLayout();
            this.pnlEmployeesCard.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.flpUserFilters.SuspendLayout();
            this.flpEmployeeActions.SuspendLayout();
            this.tabRoles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRoles)).BeginInit();
            this.splitRoles.Panel1.SuspendLayout();
            this.splitRoles.Panel2.SuspendLayout();
            this.splitRoles.SuspendLayout();
            this.pnlRoleListCard.SuspendLayout();
            this.pnlPermissionsCard.SuspendLayout();
            this.pnlRoleHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(952, 72);
            this.pageHeader.Subtitle = "Manage employee accounts, role assignments, and permissions.";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Users & Roles";
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.tabEmployees);
            this.tabUsers.Controls.Add(this.tabRoles);
            this.tabUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabUsers.Location = new System.Drawing.Point(24, 88);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.SelectedIndex = 0;
            this.tabUsers.Size = new System.Drawing.Size(952, 548);
            this.tabUsers.TabIndex = 1;
            // 
            // tabEmployees
            // 
            this.tabEmployees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabEmployees.Controls.Add(this.pnlEmployeesCard);
            this.tabEmployees.Location = new System.Drawing.Point(4, 26);
            this.tabEmployees.Name = "tabEmployees";
            this.tabEmployees.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabEmployees.Size = new System.Drawing.Size(944, 518);
            this.tabEmployees.TabIndex = 0;
            this.tabEmployees.Text = "Employees";
            // 
            // pnlEmployeesCard
            // 
            this.pnlEmployeesCard.BackColor = System.Drawing.Color.White;
            this.pnlEmployeesCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlEmployeesCard.BorderThickness = 1;
            this.pnlEmployeesCard.CardColor = System.Drawing.Color.White;
            this.pnlEmployeesCard.Controls.Add(this.pnlGridHost);
            this.pnlEmployeesCard.Controls.Add(this.paginationBar);
            this.pnlEmployeesCard.Controls.Add(this.pnlToolbar);
            this.pnlEmployeesCard.CornerRadius = 8;
            this.pnlEmployeesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmployeesCard.Location = new System.Drawing.Point(0, 12);
            this.pnlEmployeesCard.Name = "pnlEmployeesCard";
            this.pnlEmployeesCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlEmployeesCard.Size = new System.Drawing.Size(944, 506);
            this.pnlEmployeesCard.TabIndex = 0;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.flpEmployeeActions);
            this.pnlToolbar.Controls.Add(this.flpUserFilters);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlToolbar.Size = new System.Drawing.Size(912, 52);
            this.pnlToolbar.TabIndex = 0;
            // 
            // flpUserFilters
            // 
            this.flpUserFilters.AutoSize = true;
            this.flpUserFilters.Controls.Add(this.searchUsers);
            this.flpUserFilters.Controls.Add(this.cmbUserStatusFilter);
            this.flpUserFilters.Controls.Add(this.chkShowArchivedUsers);
            this.flpUserFilters.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpUserFilters.Location = new System.Drawing.Point(0, 0);
            this.flpUserFilters.Name = "flpUserFilters";
            this.flpUserFilters.Size = new System.Drawing.Size(440, 40);
            this.flpUserFilters.TabIndex = 0;
            this.flpUserFilters.WrapContents = false;
            // 
            // searchUsers
            // 
            this.searchUsers.BackColor = System.Drawing.Color.Transparent;
            this.searchUsers.DebounceMs = 300;
            this.searchUsers.Location = new System.Drawing.Point(0, 0);
            this.searchUsers.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.searchUsers.Name = "searchUsers";
            this.searchUsers.PlaceholderText = "Search name, username, role...";
            this.searchUsers.Size = new System.Drawing.Size(210, 40);
            this.searchUsers.TabIndex = 0;
            this.searchUsers.SearchChanged += new System.EventHandler<string>(this.searchUsers_SearchChanged);
            // 
            // cmbUserStatusFilter
            // 
            this.cmbUserStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbUserStatusFilter.Items.AddRange(new object[] {
            "All Status",
            "Active Only",
            "Inactive Only"});
            this.cmbUserStatusFilter.Location = new System.Drawing.Point(218, 6);
            this.cmbUserStatusFilter.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.cmbUserStatusFilter.Name = "cmbUserStatusFilter";
            this.cmbUserStatusFilter.Size = new System.Drawing.Size(112, 25);
            this.cmbUserStatusFilter.TabIndex = 1;
            this.cmbUserStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbUserStatusFilter_SelectedIndexChanged);
            // 
            // chkShowArchivedUsers
            // 
            this.chkShowArchivedUsers.AutoSize = true;
            this.chkShowArchivedUsers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowArchivedUsers.Location = new System.Drawing.Point(338, 9);
            this.chkShowArchivedUsers.Margin = new System.Windows.Forms.Padding(0, 9, 4, 0);
            this.chkShowArchivedUsers.Name = "chkShowArchivedUsers";
            this.chkShowArchivedUsers.Size = new System.Drawing.Size(108, 22);
            this.chkShowArchivedUsers.TabIndex = 2;
            this.chkShowArchivedUsers.Text = "Show Archived";
            this.chkShowArchivedUsers.CheckedChanged += new System.EventHandler(this.chkShowArchivedUsers_CheckedChanged);
            // 
            // flpEmployeeActions
            // 
            this.flpEmployeeActions.AutoSize = true;
            this.flpEmployeeActions.Controls.Add(this.btnRestoreUser);
            this.flpEmployeeActions.Controls.Add(this.btnArchiveUser);
            this.flpEmployeeActions.Controls.Add(this.btnToggleActive);
            this.flpEmployeeActions.Controls.Add(this.btnResetPassword);
            this.flpEmployeeActions.Controls.Add(this.btnEditUser);
            this.flpEmployeeActions.Controls.Add(this.btnAddUser);
            this.flpEmployeeActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpEmployeeActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpEmployeeActions.Location = new System.Drawing.Point(412, 0);
            this.flpEmployeeActions.Name = "flpEmployeeActions";
            this.flpEmployeeActions.Size = new System.Drawing.Size(500, 40);
            this.flpEmployeeActions.TabIndex = 1;
            this.flpEmployeeActions.WrapContents = false;
            // 
            // btnAddUser
            // 
            this.btnAddUser.CornerRadius = 6;
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddUser.Location = new System.Drawing.Point(376, 0);
            this.btnAddUser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(124, 38);
            this.btnAddUser.TabIndex = 0;
            this.btnAddUser.Text = "+ Add Employee";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.CornerRadius = 6;
            this.btnEditUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditUser.Enabled = false;
            this.btnEditUser.FlatAppearance.BorderSize = 0;
            this.btnEditUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditUser.Location = new System.Drawing.Point(280, 0);
            this.btnEditUser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(88, 38);
            this.btnEditUser.TabIndex = 1;
            this.btnEditUser.Text = "Edit";
            this.btnEditUser.UseVisualStyleBackColor = false;
            this.btnEditUser.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.CornerRadius = 6;
            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPassword.Enabled = false;
            this.btnResetPassword.FlatAppearance.BorderSize = 0;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetPassword.Location = new System.Drawing.Point(144, 0);
            this.btnResetPassword.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(128, 38);
            this.btnResetPassword.TabIndex = 2;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // btnToggleActive
            // 
            this.btnToggleActive.CornerRadius = 6;
            this.btnToggleActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleActive.Enabled = false;
            this.btnToggleActive.FlatAppearance.BorderSize = 0;
            this.btnToggleActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleActive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleActive.Location = new System.Drawing.Point(32, 0);
            this.btnToggleActive.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(104, 38);
            this.btnToggleActive.TabIndex = 3;
            this.btnToggleActive.Text = "Deactivate";
            this.btnToggleActive.UseVisualStyleBackColor = false;
            this.btnToggleActive.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnToggleActive.Click += new System.EventHandler(this.btnToggleActive_Click);
            // 
            // btnArchiveUser
            // 
            this.btnArchiveUser.CornerRadius = 6;
            this.btnArchiveUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArchiveUser.Enabled = false;
            this.btnArchiveUser.FlatAppearance.BorderSize = 0;
            this.btnArchiveUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchiveUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnArchiveUser.Location = new System.Drawing.Point(0, 0);
            this.btnArchiveUser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnArchiveUser.Name = "btnArchiveUser";
            this.btnArchiveUser.Size = new System.Drawing.Size(96, 38);
            this.btnArchiveUser.TabIndex = 4;
            this.btnArchiveUser.Text = "Deactivate";
            this.btnArchiveUser.UseVisualStyleBackColor = false;
            this.btnArchiveUser.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnArchiveUser.Click += new System.EventHandler(this.btnArchiveUser_Click);
            // 
            // btnRestoreUser
            // 
            this.btnRestoreUser.CornerRadius = 6;
            this.btnRestoreUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestoreUser.Enabled = false;
            this.btnRestoreUser.FlatAppearance.BorderSize = 0;
            this.btnRestoreUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestoreUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestoreUser.Location = new System.Drawing.Point(0, 0);
            this.btnRestoreUser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRestoreUser.Name = "btnRestoreUser";
            this.btnRestoreUser.Size = new System.Drawing.Size(80, 38);
            this.btnRestoreUser.TabIndex = 5;
            this.btnRestoreUser.Text = "Restore";
            this.btnRestoreUser.UseVisualStyleBackColor = false;
            this.btnRestoreUser.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnRestoreUser.Click += new System.EventHandler(this.btnRestoreUser_Click);
            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.emptyStateUsers);
            this.pnlGridHost.Controls.Add(this.dgvUsers);
            this.pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(16, 68);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Size = new System.Drawing.Size(912, 378);
            this.pnlGridHost.TabIndex = 1;
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 40;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFullName,
            this.colUsername,
            this.colRole,
            this.colEmail,
            this.colStatus,
            this.colLastLogin});
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(228)))), ((int)(((byte)(230)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.dgvUsers.DefaultCellStyle = rowStyle;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 40;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(912, 378);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
            this.dgvUsers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellDoubleClick);
            // 
            // colFullName
            // 
            this.colFullName.FillWeight = 24F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colUsername
            // 
            this.colUsername.FillWeight = 16F;
            this.colUsername.HeaderText = "Username";
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            // 
            // colRole
            // 
            this.colRole.FillWeight = 15F;
            this.colRole.HeaderText = "Role";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 20F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 10F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colLastLogin
            // 
            this.colLastLogin.FillWeight = 15F;
            this.colLastLogin.HeaderText = "Last Login";
            this.colLastLogin.Name = "colLastLogin";
            this.colLastLogin.ReadOnly = true;
            // 
            // emptyStateUsers
            // 
            this.emptyStateUsers.ActionText = "Add Employee";
            this.emptyStateUsers.BackColor = System.Drawing.Color.White;
            this.emptyStateUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyStateUsers.IconGlyph = "\uE7EF";
            this.emptyStateUsers.Location = new System.Drawing.Point(0, 0);
            this.emptyStateUsers.Message = "No employees match your search criteria.";
            this.emptyStateUsers.Name = "emptyStateUsers";
            this.emptyStateUsers.Size = new System.Drawing.Size(912, 378);
            this.emptyStateUsers.TabIndex = 1;
            this.emptyStateUsers.Title = "No employees found";
            this.emptyStateUsers.Visible = false;
            this.emptyStateUsers.ActionClicked += new System.EventHandler(this.btnAddUser_Click);
            // 
            // paginationBar
            // 
            this.paginationBar.BackColor = System.Drawing.Color.Transparent;
            this.paginationBar.CurrentPage = 1;
            this.paginationBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paginationBar.Location = new System.Drawing.Point(16, 446);
            this.paginationBar.Name = "paginationBar";
            this.paginationBar.PageSize = 25;
            this.paginationBar.Size = new System.Drawing.Size(912, 44);
            this.paginationBar.TabIndex = 2;
            this.paginationBar.PageChanged += new System.EventHandler<etlc_rms.Controls.PageChangedEventArgs>(this.paginationBar_PageChanged);
            // 
            // tabRoles
            // 
            this.tabRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabRoles.Controls.Add(this.splitRoles);
            this.tabRoles.Location = new System.Drawing.Point(4, 26);
            this.tabRoles.Name = "tabRoles";
            this.tabRoles.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabRoles.Size = new System.Drawing.Size(944, 518);
            this.tabRoles.TabIndex = 1;
            this.tabRoles.Text = "Role Permissions";
            // 
            // splitRoles
            // 
            this.splitRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRoles.Location = new System.Drawing.Point(0, 12);
            this.splitRoles.Name = "splitRoles";
            this.splitRoles.Panel1.Controls.Add(this.pnlRoleListCard);
            this.splitRoles.Panel2.Controls.Add(this.pnlPermissionsCard);
            this.splitRoles.Size = new System.Drawing.Size(944, 506);
            this.splitRoles.SplitterDistance = 260;
            this.splitRoles.SplitterWidth = 12;
            this.splitRoles.TabIndex = 0;
            // 
            // pnlRoleListCard
            // 
            this.pnlRoleListCard.BackColor = System.Drawing.Color.White;
            this.pnlRoleListCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlRoleListCard.BorderThickness = 1;
            this.pnlRoleListCard.CardColor = System.Drawing.Color.White;
            this.pnlRoleListCard.Controls.Add(this.lstRoles);
            this.pnlRoleListCard.Controls.Add(this.lblRolesHeading);
            this.pnlRoleListCard.CornerRadius = 8;
            this.pnlRoleListCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoleListCard.Location = new System.Drawing.Point(0, 0);
            this.pnlRoleListCard.Name = "pnlRoleListCard";
            this.pnlRoleListCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlRoleListCard.Size = new System.Drawing.Size(260, 506);
            this.pnlRoleListCard.TabIndex = 0;
            // 
            // lblRolesHeading
            // 
            this.lblRolesHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRolesHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRolesHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblRolesHeading.Location = new System.Drawing.Point(16, 16);
            this.lblRolesHeading.Name = "lblRolesHeading";
            this.lblRolesHeading.Size = new System.Drawing.Size(228, 30);
            this.lblRolesHeading.TabIndex = 0;
            this.lblRolesHeading.Text = "Roles";
            // 
            // lstRoles
            // 
            this.lstRoles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstRoles.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRoles.ItemHeight = 32;
            this.lstRoles.Location = new System.Drawing.Point(16, 46);
            this.lstRoles.Name = "lstRoles";
            this.lstRoles.Size = new System.Drawing.Size(228, 444);
            this.lstRoles.TabIndex = 1;
            this.lstRoles.SelectedIndexChanged += new System.EventHandler(this.lstRoles_SelectedIndexChanged);
            // 
            // pnlPermissionsCard
            // 
            this.pnlPermissionsCard.BackColor = System.Drawing.Color.White;
            this.pnlPermissionsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlPermissionsCard.BorderThickness = 1;
            this.pnlPermissionsCard.CardColor = System.Drawing.Color.White;
            this.pnlPermissionsCard.Controls.Add(this.clbPermissions);
            this.pnlPermissionsCard.Controls.Add(this.pnlRoleHeader);
            this.pnlPermissionsCard.CornerRadius = 8;
            this.pnlPermissionsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPermissionsCard.Location = new System.Drawing.Point(0, 0);
            this.pnlPermissionsCard.Name = "pnlPermissionsCard";
            this.pnlPermissionsCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlPermissionsCard.Size = new System.Drawing.Size(672, 506);
            this.pnlPermissionsCard.TabIndex = 0;
            // 
            // pnlRoleHeader
            // 
            this.pnlRoleHeader.Controls.Add(this.btnSavePermissions);
            this.pnlRoleHeader.Controls.Add(this.lblRoleDesc);
            this.pnlRoleHeader.Controls.Add(this.lblRoleTitle);
            this.pnlRoleHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRoleHeader.Location = new System.Drawing.Point(16, 16);
            this.pnlRoleHeader.Name = "pnlRoleHeader";
            this.pnlRoleHeader.Size = new System.Drawing.Size(640, 56);
            this.pnlRoleHeader.TabIndex = 0;
            // 
            // lblRoleTitle
            // 
            this.lblRoleTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoleTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblRoleTitle.Location = new System.Drawing.Point(0, 0);
            this.lblRoleTitle.Name = "lblRoleTitle";
            this.lblRoleTitle.Size = new System.Drawing.Size(460, 26);
            this.lblRoleTitle.TabIndex = 0;
            this.lblRoleTitle.Text = "Role Permissions";
            // 
            // lblRoleDesc
            // 
            this.lblRoleDesc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoleDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblRoleDesc.Location = new System.Drawing.Point(0, 28);
            this.lblRoleDesc.Name = "lblRoleDesc";
            this.lblRoleDesc.Size = new System.Drawing.Size(460, 22);
            this.lblRoleDesc.TabIndex = 1;
            this.lblRoleDesc.Text = "Select a role to configure its permissions.";
            // 
            // btnSavePermissions
            // 
            this.btnSavePermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePermissions.CornerRadius = 6;
            this.btnSavePermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePermissions.FlatAppearance.BorderSize = 0;
            this.btnSavePermissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePermissions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePermissions.Location = new System.Drawing.Point(492, 6);
            this.btnSavePermissions.Name = "btnSavePermissions";
            this.btnSavePermissions.Size = new System.Drawing.Size(148, 38);
            this.btnSavePermissions.TabIndex = 2;
            this.btnSavePermissions.Text = "Save Permissions";
            this.btnSavePermissions.UseVisualStyleBackColor = false;
            this.btnSavePermissions.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnSavePermissions.Click += new System.EventHandler(this.btnSavePermissions_Click);
            // 
            // clbPermissions
            // 
            this.clbPermissions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbPermissions.CheckOnClick = true;
            this.clbPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbPermissions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbPermissions.FormattingEnabled = true;
            this.clbPermissions.Location = new System.Drawing.Point(16, 72);
            this.clbPermissions.Name = "clbPermissions";
            this.clbPermissions.Size = new System.Drawing.Size(640, 418);
            this.clbPermissions.TabIndex = 1;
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
            // UsersView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.tabUsers);
            this.Controls.Add(this.pageHeader);
            this.Name = "UsersView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.tabUsers.ResumeLayout(false);
            this.tabEmployees.ResumeLayout(false);
            this.pnlEmployeesCard.ResumeLayout(false);
            this.pnlGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.flpUserFilters.ResumeLayout(false);
            this.flpUserFilters.PerformLayout();
            this.flpEmployeeActions.ResumeLayout(false);
            this.tabRoles.ResumeLayout(false);
            this.splitRoles.Panel1.ResumeLayout(false);
            this.splitRoles.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRoles)).EndInit();
            this.splitRoles.ResumeLayout(false);
            this.pnlRoleListCard.ResumeLayout(false);
            this.pnlPermissionsCard.ResumeLayout(false);
            this.pnlRoleHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
