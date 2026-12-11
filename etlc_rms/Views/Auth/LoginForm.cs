using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Auth
{
    public partial class LoginForm : Form
    {
        private AuthApiService _authService;

        public LoginForm()
        {
            InitializeComponent();
        }

        public void Initialize(AuthApiService authService, string storeName = null)
        {
            _authService = authService;
            if (!string.IsNullOrWhiteSpace(storeName))
            {
                lblStoreName.Text = storeName;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            txtUsername.FocusInput();
        }

        private async void btnSignIn_Click(object sender, EventArgs e)
        {
            await SignInAsync();
        }

        private async Task SignInAsync()
        {
            if (_authService == null)
            {
                return;
            }

            lblErrorBanner.Visible = false;
            txtUsername.ClearError();
            txtPassword.ClearError();

            string username = txtUsername.InputText.Trim();
            string password = txtPassword.InputText;

            bool valid = true;
            if (string.IsNullOrWhiteSpace(username))
            {
                txtUsername.ErrorMessage = "Please enter your username.";
                valid = false;
            }
            if (string.IsNullOrEmpty(password))
            {
                txtPassword.ErrorMessage = "Please enter your password.";
                valid = false;
            }

            if (!valid)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await _authService.LoginAsync(username, password);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ApiException ex)
            {
                lblErrorBanner.Text = ex.Message;
                lblErrorBanner.Visible = true;
                txtPassword.FocusInput();
            }
            catch (Exception)
            {
                lblErrorBanner.Text = "Unable to sign in right now. Please try again.";
                lblErrorBanner.Visible = true;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            btnSignIn.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            if (busy)
            {
                loadingOverlay.ShowLoading("Signing in...");
            }
            else
            {
                loadingOverlay.HideLoading();
            }
        }
    }
}
