using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Purchasing;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Purchasing
{
    public partial class SupplierEditorDialog : Form
    {
        private SuppliersApiService _suppliersService;
        private SupplierDto _editing;

        public SupplierEditorDialog()
        {
            InitializeComponent();
        }

        public void Initialize(SuppliersApiService suppliersService, SupplierDto editing = null)
        {
            _suppliersService = suppliersService;
            _editing = editing;

            if (_editing != null)
            {
                Text = "Edit Supplier";
                lblTitle.Text = "Edit Supplier #" + _editing.Id;
                txtName.InputText = _editing.Name;
                txtContact.InputText = _editing.ContactPerson ?? string.Empty;
                txtPhone.SetPhPhone(_editing.Phone);
                txtEmail.InputText = _editing.Email ?? string.Empty;
                numTerms.Value = _editing.PaymentTermsDays < 0 ? 0 : _editing.PaymentTermsDays;
            }
            else
            {
                Text = "Add Supplier";
                lblTitle.Text = "Add Supplier";
                numTerms.Value = 30;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_suppliersService == null) return;

            lblError.Visible = false;
            txtName.ClearError();
            txtPhone.ClearError();

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtName.InputText))
            {
                txtName.ErrorMessage = "Supplier name is required.";
                valid = false;
            }
            string formattedPhone;
            string phoneError;
            if (!txtPhone.TryGetPhPhone(out formattedPhone, out phoneError))
            {
                txtPhone.ErrorMessage = phoneError;
                valid = false;
            }
            if (!valid) return;

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving supplier...");
            try
            {
                var req = new SaveSupplierRequest
                {
                    SupplierCode = _editing != null ? _editing.SupplierCode : string.Empty,
                    Name = txtName.InputText.Trim(),
                    ContactPerson = txtContact.InputText.Trim(),
                    Phone = formattedPhone,
                    Email = txtEmail.InputText.Trim(),
                    PaymentTermsDays = (int)numTerms.Value,
                    IsActive = _editing != null ? (_editing.IsActive && !_editing.IsDeleted) : true
                };

                if (_editing == null) await _suppliersService.CreateSupplierAsync(req);
                else await _suppliersService.UpdateSupplierAsync(_editing.Id, req);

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
