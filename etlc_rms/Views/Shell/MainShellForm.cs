using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;
using etlc_rms.Views.Auth;
using etlc_rms.Views.Warranties;

namespace etlc_rms.Views.Shell
{
    public partial class MainShellForm : Form
    {
        private Session _session;
        private ApiClient _apiClient;
        private AuthApiService _authService;
        private UsersApiService _usersService;
        private InventoryApiService _inventoryService;
        private CrmApiService _crmService;
        private PosApiService _posService;
        private PurchasingApiService _purchasingService;
        private SuppliersApiService _suppliersService;
        private DisbursementApiService _disbursementService;
        private ReportsApiService _reportsService;
        private SettingsApiService _settingsService;
        private AuditApiService _auditService;
        private WarrantiesView _warrantiesView;
        private SidebarButton _btnNavWarranties;
        private readonly Navigator _navigator = new Navigator();

        private bool _sidebarCollapsed;
        private bool _manualSidebarOverride;
        private bool _signingOut;
        private bool _layoutReady;
        private int _expandedSidebarWidth = Theme.SidebarExpandedWidth;
        private int _collapsedSidebarWidth = Theme.SidebarCollapsedWidth;

        public bool SignedOut { get; private set; }

        public MainShellForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            _expandedSidebarWidth = Math.Max(Theme.SidebarExpandedWidth, pnlSidebar.Width);
            _collapsedSidebarWidth = Math.Max(Theme.SidebarCollapsedWidth, btnMenuToggle.Width);
            _layoutReady = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                {
                    cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED prevents child control flicker
                }
                return cp;
            }
        }

        public void Initialize(
            Session session,
            ApiClient apiClient,
            AuthApiService authService,
            UsersApiService usersService,
            InventoryApiService inventoryService,
            CrmApiService crmService,
            PosApiService posService,
            PurchasingApiService purchasingService,
            SuppliersApiService suppliersService,
            DisbursementApiService disbursementService,
            ReportsApiService reportsService,
            SettingsApiService settingsService,
            AuditApiService auditService)
        {
            _session = session;
            _apiClient = apiClient;
            _authService = authService;
            _usersService = usersService;
            _inventoryService = inventoryService;
            _crmService = crmService;
            _posService = posService;
            _purchasingService = purchasingService;
            _suppliersService = suppliersService;
            _disbursementService = disbursementService;
            _reportsService = reportsService;
            _settingsService = settingsService;
            _auditService = auditService;

            _apiClient.SessionExpired += ApiClient_SessionExpired;
            _navigator.Navigated += Navigator_Navigated;

            dashboardView.Initialize(_reportsService, ShowToast);
            usersView.Initialize(_usersService, _session, ShowToast);
            productsView.Initialize(_inventoryService, _session, ShowToast);
            inventoryView.Initialize(_inventoryService, _session, ShowToast);
            crmView.Initialize(_crmService, _session, ShowToast);
            crmView.SetInventoryService(_inventoryService);

            EnsureWarrantiesModule();
            _warrantiesView.Initialize(_crmService, _inventoryService, ShowToast);
            posView.Initialize(_posService, _inventoryService, _crmService, _session, ShowToast);
            purchasingView.Initialize(_purchasingService, _suppliersService, _inventoryService, _session, ShowToast);
            disbursementView.Initialize(_disbursementService, _purchasingService, _suppliersService, _session, ShowToast);
            reportsView.Initialize(_reportsService, _session, ShowToast);
            settingsView.Initialize(_settingsService, _session, ShowToast);
            auditLogsView.Initialize(_auditService, ShowToast);

            _navigator.Register("Dashboard", dashboardView, btnNavDashboard);
            _navigator.Register("Pos", posView, btnNavPos);
            _navigator.Register("Crm", crmView, btnNavCrm);
            _navigator.Register("Warranties", _warrantiesView, _btnNavWarranties);
            _navigator.Register("Products", productsView, btnNavProducts);
            _navigator.Register("Inventory", inventoryView, btnNavInventory);
            _navigator.Register("Purchasing", purchasingView, btnNavPurchasing);
            _navigator.Register("Disbursement", disbursementView, btnNavDisbursement);
            _navigator.Register("Reports", reportsView, btnNavReports);
            _navigator.Register("Users", usersView, btnNavUsers);
            _navigator.Register("AuditLogs", auditLogsView, btnNavAuditLogs);
            _navigator.Register("Settings", settingsView, btnNavSettings);

            ApplySessionHeader();
            ApplyRoleVisibility();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _session == null)
            {
                return;
            }

            ApplyResponsiveSidebar();

            if (_session.CurrentUser != null && _session.CurrentUser.MustChangePassword)
            {
                ShowToast("Please change your temporary password.", ToastTone.Warning);
                using (var dlg = new ChangePasswordDialog())
                {
                    dlg.Initialize(_authService);
                    dlg.ShowDialog(this);
                }
            }

            await NavigateToFirstPermittedModuleAsync();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || !_layoutReady)
            {
                return;
            }
            ApplyResponsiveSidebar();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_apiClient != null)
            {
                _apiClient.SessionExpired -= ApiClient_SessionExpired;
            }
            base.OnFormClosed(e);
        }

        private void ApplySessionHeader()
        {
            if (_session == null || _session.CurrentUser == null)
            {
                return;
            }

            lblUserName.Text = _session.CurrentUser.FullName;
            lblUserRole.Text = _session.CurrentUser.RoleName;
        }

        private void ApplyRoleVisibility()
        {
            if (_session == null)
            {
                return;
            }

            btnNavDashboard.Visible = _session.HasPermission(Permissions.Dashboard.View);
            btnNavPos.Visible = _session.HasAnyPermission(Permissions.Pos.View, Permissions.Pos.Sell, Permissions.Shifts.ManageOwn);
            btnNavCrm.Visible = _session.HasAnyPermission(Permissions.Customers.View, Permissions.Loyalty.View, Permissions.Promotions.View);
            bool isCashier = _session.CurrentUser != null
                && string.Equals(_session.CurrentUser.RoleName, "Cashier", StringComparison.OrdinalIgnoreCase);
            btnNavProducts.Visible = !isCashier && _session.HasAnyPermission(Permissions.Products.View, Permissions.Categories.View);
            btnNavInventory.Visible = !isCashier && _session.HasAnyPermission(Permissions.Products.View, Permissions.StockAdjustments.View);
            btnNavPurchasing.Visible = _session.HasAnyPermission(Permissions.Suppliers.View, Permissions.PurchaseOrders.View, Permissions.GoodsReceipts.View);
            btnNavDisbursement.Visible = _session.HasAnyPermission(Permissions.Invoices.View, Permissions.Disbursements.View, Permissions.Expenses.View);
            bool isManagerOrSupervisor = _session.CurrentUser != null
                && (string.Equals(_session.CurrentUser.RoleName, "Manager", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(_session.CurrentUser.RoleName, "Supervisor", StringComparison.OrdinalIgnoreCase));
            btnNavReports.Visible = isManagerOrSupervisor && _session.HasAnyPermission(
                Permissions.Reports.Sales,
                Permissions.Reports.OwnSales,
                Permissions.Reports.Inventory,
                Permissions.Reports.Financial,
                Permissions.Reports.Operational,
                Permissions.Audit.View);
            btnNavUsers.Visible = _session.HasAnyPermission(Permissions.Users.View, Permissions.Roles.View);
            btnNavAuditLogs.Visible = _session.HasPermission(Permissions.Audit.View)
                && _session.CurrentUser != null
                && string.Equals(_session.CurrentUser.RoleName, "Manager", StringComparison.OrdinalIgnoreCase);
            btnNavSettings.Visible = _session.HasAnyPermission(Permissions.Settings.View, Permissions.Sync.View);
            if (_btnNavWarranties != null)
            {
                _btnNavWarranties.Visible = _session.HasPermission(Permissions.Customers.View);
            }
        }

        private void EnsureWarrantiesModule()
        {
            if (_warrantiesView != null)
            {
                return;
            }

            _warrantiesView = new WarrantiesView
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            pnlContent.Controls.Add(_warrantiesView);

            _btnNavWarranties = new SidebarButton
            {
                Text = "Warranties",
                IconGlyph = "\uE730",
                Dock = DockStyle.Top,
                Height = 44,
                AccessibleName = "Warranties"
            };
            _btnNavWarranties.Click += async (s, e) => await _navigator.NavigateAsync("Warranties");

            if (btnNavCrm != null && btnNavCrm.Parent != null)
            {
                var parent = btnNavCrm.Parent;
                int crmIdx = parent.Controls.GetChildIndex(btnNavCrm);
                parent.Controls.Add(_btnNavWarranties);
                parent.Controls.SetChildIndex(_btnNavWarranties, crmIdx);
            }
        }

        private async Task NavigateToFirstPermittedModuleAsync()
        {
            var ordered = new[]
            {
                new { Key = "Dashboard", Button = btnNavDashboard },
                new { Key = "Pos", Button = btnNavPos },
                new { Key = "Products", Button = btnNavProducts },
                new { Key = "Inventory", Button = btnNavInventory },
                new { Key = "Disbursement", Button = btnNavDisbursement },
                new { Key = "Purchasing", Button = btnNavPurchasing },
                new { Key = "Crm", Button = btnNavCrm },
                new { Key = "Reports", Button = btnNavReports },
                new { Key = "Users", Button = btnNavUsers },
                new { Key = "Settings", Button = btnNavSettings }
            };

            for (int i = 0; i < ordered.Length; i++)
            {
                if (ordered[i].Button.Visible)
                {
                    await _navigator.NavigateAsync(ordered[i].Key);
                    return;
                }
            }
        }

        private void ApplyResponsiveSidebar()
        {
            if (_manualSidebarOverride)
            {
                return;
            }

            bool shouldCollapse = Width < 1366;
            if (shouldCollapse != _sidebarCollapsed)
            {
                SetSidebarCollapsed(shouldCollapse);
            }
        }

        private void SetSidebarCollapsed(bool collapsed)
        {
            SuspendLayout();
            pnlSidebar.SuspendLayout();
            try
            {
                _sidebarCollapsed = collapsed;
                pnlSidebar.Width = collapsed ? _collapsedSidebarWidth : _expandedSidebarWidth;
                lblBrandName.Visible = !collapsed;

                btnNavDashboard.IsCollapsed = collapsed;
                btnNavPos.IsCollapsed = collapsed;
                btnNavCrm.IsCollapsed = collapsed;
                btnNavProducts.IsCollapsed = collapsed;
                btnNavInventory.IsCollapsed = collapsed;
                btnNavPurchasing.IsCollapsed = collapsed;
                btnNavDisbursement.IsCollapsed = collapsed;
                btnNavReports.IsCollapsed = collapsed;
                btnNavUsers.IsCollapsed = collapsed;
                btnNavAuditLogs.IsCollapsed = collapsed;
                btnNavSettings.IsCollapsed = collapsed;
            }
            finally
            {
                pnlSidebar.ResumeLayout(true);
                ResumeLayout(true);
            }
        }

        public void ShowToast(string message, ToastTone tone)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, ToastTone>(ShowToast), message, tone);
                return;
            }
            toastPanel.ShowToast(message, tone);
        }

        private void Navigator_Navigated(object sender, string title)
        {
            lblPageTitle.Text = title;
        }

        private void ApiClient_SessionExpired(object sender, EventArgs e)
        {
            if (_signingOut || IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => HandleSessionExpired()));
            }
            else
            {
                HandleSessionExpired();
            }
        }

        private void HandleSessionExpired()
        {
            _signingOut = true;
            MessageBox.Show(
                this,
                "Your session has expired. Please sign in again.",
                "Session Expired",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            SignedOut = true;
            Close();
        }

        private void btnMenuToggle_Click(object sender, EventArgs e)
        {
            _manualSidebarOverride = true;
            SetSidebarCollapsed(!_sidebarCollapsed);
        }

        private async void btnNavDashboard_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Dashboard"); }
        private async void btnNavPos_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Pos"); }
        private async void btnNavCrm_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Crm"); }
        private async void btnNavProducts_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Products"); }
        private async void btnNavInventory_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Inventory"); }
        private async void btnNavPurchasing_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Purchasing"); }
        private async void btnNavDisbursement_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Disbursement"); }
        private async void btnNavReports_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Reports"); }
        private async void btnNavUsers_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Users"); }
        private async void btnNavAuditLogs_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("AuditLogs"); }
        private async void btnNavSettings_Click(object sender, EventArgs e) { await _navigator.NavigateAsync("Settings"); }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (_authService == null)
            {
                return;
            }

            using (var dlg = new ChangePasswordDialog())
            {
                dlg.Initialize(_authService);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ShowToast("Password changed successfully.", ToastTone.Success);
                }
            }
        }

        private async void btnSignOut_Click(object sender, EventArgs e)
        {
            _signingOut = true;
            btnSignOut.Enabled = false;
            try
            {
                if (_authService != null)
                {
                    await _authService.LogoutAsync();
                }
                SignedOut = true;
                Close();
            }
            finally
            {
                btnSignOut.Enabled = true;
            }
        }
    }
}
