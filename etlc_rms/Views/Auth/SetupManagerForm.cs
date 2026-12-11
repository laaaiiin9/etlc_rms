using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Auth;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Auth
{
    public partial class SetupManagerForm : Form
    {
        private AuthApiService _authService;

        public SetupManagerForm()
        {
            InitializeComponent();
        }

        public void Initialize(AuthApiService authService, string defaultStoreName)
        {
            _authService = authService;
            if (!string.IsNullOrWhiteSpace(defaultStoreName))
            {
                txtStoreName.InputText = defaultStoreName;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            txtStoreName.FocusInput();
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            await CreateManagerAsync();
        }

        private async Task CreateManagerAsync()
        {
            if (_authService == null)
            {
                return;
            }

            lblErrorBanner.Visible = false;
            txtStoreName.ClearError();
            txtFullName.ClearError();
            txtUsername.ClearError();
            txtPassword.ClearError();
            txtConfirmPassword.ClearError();

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtStoreName.InputText))
            {
                txtStoreName.ErrorMessage = "Store name is required.";
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.InputText))
            {
                txtFullName.ErrorMessage = "Manager full name is required.";
                valid = false;
            }
            if (txtUsername.InputText.Trim().Length < 3)
            {
                txtUsername.ErrorMessage = "Username must be at least 3 characters.";
                valid = false;
            }
            if (txtPassword.InputText.Length < 8)
            {
                txtPassword.ErrorMessage = "Password must be at least 8 characters.";
                valid = false;
            }
            if (!string.Equals(txtPassword.InputText, txtConfirmPassword.InputText, StringComparison.Ordinal))
            {
                txtConfirmPassword.ErrorMessage = "Passwords do not match.";
                valid = false;
            }

            if (!valid)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await _authService.SetupFirstManagerAsync(new SetupManagerRequest
                {
                    StoreName = txtStoreName.InputText.Trim(),
                    FullName = txtFullName.InputText.Trim(),
                    Username = txtUsername.InputText.Trim(),
                    Password = txtPassword.InputText
                });

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ApiException ex)
            {
                lblErrorBanner.Text = ex.Message;
                lblErrorBanner.Visible = true;
            }
            catch (Exception)
            {
                lblErrorBanner.Text = "Unable to complete setup. Please try again.";
                lblErrorBanner.Visible = true;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            btnCreate.Enabled = !busy;
            if (busy)
            {
                loadingOverlay.ShowLoading("Creating Manager account...");
            }
            else
            {
                loadingOverlay.HideLoading();
            }
        }
    }
}
