using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Crm;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Crm
{
    public partial class CustomerEditorDialog : Form
    {
        private CrmApiService _crmService;
        private CustomerDto _editing;

        public CustomerEditorDialog()
        {
            InitializeComponent();
        }

        public void Initialize(CrmApiService crmService, CustomerDto editing = null)
        {
            _crmService = crmService;
            _editing = editing;

            if (_editing != null)
            {
                Text = "Edit Customer";
                lblTitle.Text = "Edit Customer";
                txtFirstName.InputText = _editing.FirstName;
                txtLastName.InputText = _editing.LastName;
                txtPhone.InputText = _editing.Phone ?? string.Empty;
                txtEmail.InputText = _editing.Email ?? string.Empty;
                txtAddress.InputText = _editing.Address ?? string.Empty;
                chkConsent.Checked = _editing.ContactConsent;
                chkActive.Checked = _editing.IsActive;
            }
            else
            {
                Text = "Register Customer";
                lblTitle.Text = "Register Customer";
                chkConsent.Checked = true;
                chkActive.Checked = true;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_crmService == null) return;

            lblError.Visible = false;
            txtFirstName.ClearError();
            txtLastName.ClearError();

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtFirstName.InputText))
            {
                txtFirstName.ErrorMessage = "First name is required.";
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.InputText))
            {
                txtLastName.ErrorMessage = "Last name is required.";
                valid = false;
            }
            if (!valid) return;

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving customer...");
            try
            {
                var req = new SaveCustomerRequest
                {
                    FirstName = txtFirstName.InputText.Trim(),
                    LastName = txtLastName.InputText.Trim(),
                    Phone = txtPhone.InputText.Trim(),
                    Email = txtEmail.InputText.Trim(),
                    Address = txtAddress.InputText.Trim(),
                    ContactConsent = chkConsent.Checked,
                    IsActive = chkActive.Checked
                };

                if (_editing == null)
                {
                    await _crmService.CreateCustomerAsync(req);
                }
                else
                {
                    await _crmService.UpdateCustomerAsync(_editing.Id, req);
                }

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
