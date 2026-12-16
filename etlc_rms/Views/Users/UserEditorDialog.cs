using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Users;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Users
{
    public partial class UserEditorDialog : Form
    {
        private UsersApiService _usersService;
        private UserDto _editingUser;

        public UserEditorDialog()
        {
            InitializeComponent();
        }

        public void Initialize(UsersApiService usersService, List<RoleDto> roles, UserDto editingUser = null)
        {
            _usersService = usersService;
            _editingUser = editingUser;

            cmbRole.DataSource = roles;
            cmbRole.DisplayMember = "Name";
            cmbRole.ValueMember = "Id";

            if (_editingUser != null)
            {
                Text = "Edit Employee";
                lblTitle.Text = "Edit Employee";
                txtUsername.InputText = _editingUser.Username;
                txtUsername.ReadOnly = true;
                txtFullName.InputText = _editingUser.FullName;
                txtEmail.InputText = _editingUser.Email ?? string.Empty;
                txtPhone.SetPhPhone(_editingUser.Phone);
                cmbRole.SelectedValue = _editingUser.RoleId;
                txtPassword.Visible = false;
            }
            else
            {
                Text = "Add Employee";
                lblTitle.Text = "Add Employee";
                txtUsername.ReadOnly = false;
                txtPassword.Visible = true;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_usersService == null)
            {
                return;
            }

            lblError.Visible = false;
            txtUsername.ClearError();
            txtFullName.ClearError();
            txtPassword.ClearError();
            txtPhone.ClearError();

            bool valid = true;
            if (_editingUser == null && txtUsername.InputText.Trim().Length < 3)
            {
                txtUsername.ErrorMessage = "Username must be at least 3 characters.";
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.InputText))
            {
                txtFullName.ErrorMessage = "Full name is required.";
                valid = false;
            }
            if (_editingUser == null && txtPassword.InputText.Length < 8)
            {
                txtPassword.ErrorMessage = "Temporary password must be at least 8 characters.";
                valid = false;
            }
            if (cmbRole.SelectedValue == null)
            {
                lblError.Text = "Please select a role.";
                lblError.Visible = true;
                valid = false;
            }

            string formattedPhone;
            string phoneError;
            if (!txtPhone.TryGetPhPhone(out formattedPhone, out phoneError))
            {
                txtPhone.ErrorMessage = phoneError;
                valid = false;
            }

            if (!valid)
            {
                return;
            }

            int roleId = (int)cmbRole.SelectedValue;
            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving employee...");
            try
            {
                if (_editingUser == null)
                {
                    await _usersService.CreateUserAsync(new CreateUserRequest
                    {
                        Username = txtUsername.InputText.Trim(),
                        FullName = txtFullName.InputText.Trim(),
                        Email = txtEmail.InputText.Trim(),
                        Phone = formattedPhone,
                        RoleId = roleId,
                        Password = txtPassword.InputText
                    });
                }
                else
                {
                    await _usersService.UpdateUserAsync(_editingUser.Id, new UpdateUserRequest
                    {
                        FullName = txtFullName.InputText.Trim(),
                        Email = txtEmail.InputText.Trim(),
                        Phone = formattedPhone,
                        RoleId = roleId
                    });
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
