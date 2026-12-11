using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Auth
{
    public partial class ChangePasswordDialog : Form
    {
        private AuthApiService _authService;

        public ChangePasswordDialog()
        {
            InitializeComponent();
        }

        public void Initialize(AuthApiService authService)
        {
            _authService = authService;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SavePasswordAsync();
        }

        private async Task SavePasswordAsync()
        {
            if (_authService == null)
            {
                return;
            }

            lblError.Visible = false;
            txtCurrent.ClearError();
            txtNew.ClearError();
            txtConfirm.ClearError();

            bool valid = true;
            if (string.IsNullOrEmpty(txtCurrent.InputText))
            {
                txtCurrent.ErrorMessage = "Current password is required.";
                valid = false;
            }
            if (txtNew.InputText.Length < 8)
            {
                txtNew.ErrorMessage = "New password must be at least 8 characters.";
                valid = false;
            }
            if (!string.Equals(txtNew.InputText, txtConfirm.InputText, StringComparison.Ordinal))
            {
                txtConfirm.ErrorMessage = "Passwords do not match.";
                valid = false;
            }
            if (!valid)
            {
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Updating password...");
            try
            {
                await _authService.ChangePasswordAsync(txtCurrent.InputText, txtNew.InputText);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ApiException ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
            finally
            {
                btnSave.Enabled = true;
                loadingOverlay.HideLoading();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
