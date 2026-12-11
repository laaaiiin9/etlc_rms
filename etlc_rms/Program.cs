using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Auth;
using etlc_rms.Services;
using etlc_rms.Services.Http;
using etlc_rms.Views.Auth;
using etlc_rms.Views.Shell;

namespace etlc_rms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new RmsApplicationContext());
        }
    }

    internal sealed class RmsApplicationContext : ApplicationContext
    {
        private readonly Session _session;
        private readonly ApiClient _apiClient;
        private readonly AuthApiService _authService;
        private readonly UsersApiService _usersService;
        private readonly InventoryApiService _inventoryService;
        private readonly CrmApiService _crmService;
        private readonly PosApiService _posService;
        private readonly PurchasingApiService _purchasingService;
        private readonly SuppliersApiService _suppliersService;
        private readonly AuditApiService _auditService;

        public RmsApplicationContext()
        {
            _session = new Session();
            _apiClient = new ApiClient(_session);
            _authService = new AuthApiService(_apiClient, _session);
            _usersService = new UsersApiService(_apiClient);
            _inventoryService = new InventoryApiService(_apiClient);
            _crmService = new CrmApiService(_apiClient);
            _posService = new PosApiService(_apiClient);
            _purchasingService = new PurchasingApiService(_apiClient);
            _suppliersService = new SuppliersApiService(_apiClient);
            _auditService = new AuditApiService(_apiClient);

            StartFlowAsync();
        }

        private async void StartFlowAsync()
        {
            while (true)
            {
                SetupStatusResponse status = await FetchSetupStatusWithRetryAsync();
                if (status == null)
                {
                    ExitThread();
                    return;
                }

                bool authenticated = false;
                if (status.RequiresSetup)
                {
                    using (var setupForm = new SetupManagerForm())
                    {
                        setupForm.Initialize(_authService, status.StoreName);
                        if (setupForm.ShowDialog() != DialogResult.OK)
                        {
                            ExitThread();
                            return;
                        }
                        authenticated = _session.IsAuthenticated;
                    }
                }
                else
                {
                    using (var loginForm = new LoginForm())
                    {
                        loginForm.Initialize(_authService, status.StoreName);
                        if (loginForm.ShowDialog() != DialogResult.OK)
                        {
                            ExitThread();
                            return;
                        }
                        authenticated = _session.IsAuthenticated;
                    }
                }

                if (!authenticated)
                {
                    ExitThread();
                    return;
                }

                bool signedOut;
                using (var shell = new MainShellForm())
                {
                    shell.Initialize(_session, _apiClient, _authService, _usersService, _inventoryService, _crmService, _posService, _purchasingService, _suppliersService, _auditService);
                    shell.ShowDialog();
                    signedOut = shell.SignedOut;
                }

                if (!signedOut)
                {
                    ExitThread();
                    return;
                }
            }
        }

        private async Task<SetupStatusResponse> FetchSetupStatusWithRetryAsync()
        {
            while (true)
            {
                try
                {
                    return await _authService.GetSetupStatusAsync();
                }
                catch (ApiException ex)
                {
                    var result = MessageBox.Show(
                        ex.Message + "\n\nStart the local ETLC RMS API service (http://localhost:5080) and click Retry.",
                        "Local Service Unavailable",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Retry)
                    {
                        return null;
                    }
                }
            }
        }
    }
}
