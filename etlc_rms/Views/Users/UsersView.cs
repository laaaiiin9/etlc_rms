using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Users;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Users
{
    public partial class UsersView : UserControl, IModuleView
    {
        private UsersApiService _usersService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        private List<UserDto> _users = new List<UserDto>();
        private List<RoleDto> _roles = new List<RoleDto>();
        private List<PermissionDto> _permissions = new List<PermissionDto>();
        private int _currentPage = 1;
        private int _pageSize = 25;
        private string _search = string.Empty;
        private bool _loadingPermissions;

        public UsersView()
        {
            InitializeComponent();
            UiHelpers.ConfigureGridDefaults(dgvUsers);
            cmbUserStatusFilter.SelectedIndex = 0;
        }

        public string PageTitle
        {
            get { return "Users & Roles"; }
        }

        public void Initialize(UsersApiService usersService, Session session, Action<string, ToastTone> showToast)
        {
            _usersService = usersService;
            _session = session;
            _showToast = showToast;
            ApplyPermissions();
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _usersService == null)
            {
                return;
            }

            loadingOverlay.ShowLoading("Loading users and roles...");
            try
            {
                await LoadRolesAndPermissionsAsync();
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private void ApplyPermissions()
        {
            bool canManageUsers = _session != null && _session.HasPermission(Permissions.Users.Manage);
            bool canManageRoles = _session != null && _session.HasPermission(Permissions.Roles.Manage);

            btnAddUser.Visible = canManageUsers;
            btnEditUser.Visible = canManageUsers;
            btnToggleActive.Visible = false;
            btnArchiveUser.Visible = false;
            btnRestoreUser.Visible = false;
            chkShowArchivedUsers.Visible = false;
            btnResetPassword.Visible = canManageUsers;
            btnSavePermissions.Visible = canManageRoles;
            clbPermissions.Enabled = canManageRoles;

            if (canManageUsers)
            {
                UiHelpers.AttachInlineStatusToggle<UserDto>(
                    dgvUsers,
                    "colUserToggle",
                    u => u.IsActive && !u.IsDeleted,
                    u => u.FullName,
                    async u =>
                    {
                        try
                        {
                            await _usersService.DeactivateUserAsync(u.Id);
                            Notify("User deactivated.", ToastTone.Success);
                            await LoadUsersPageAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    },
                    async u =>
                    {
                        try
                        {
                            if (u.IsDeleted) await _usersService.RestoreUserAsync(u.Id);
                            else await _usersService.ActivateUserAsync(u.Id);
                            Notify("User activated.", ToastTone.Success);
                            await LoadUsersPageAsync();
                        }
                        catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
                    });
            }
        }

        private async Task LoadUsersPageAsync()
        {
            bool includeArchived = cmbUserStatusFilter.SelectedIndex != 1;
            var result = await _usersService.GetUsersAsync(_currentPage, _pageSize, _search, includeArchived);
            _users = result.Items ?? new List<UserDto>();

            if (cmbUserStatusFilter.SelectedIndex == 1)
            {
                _users = _users.Where(u => u.IsActive && !u.IsDeleted).ToList();
            }
            else if (cmbUserStatusFilter.SelectedIndex == 2)
            {
                _users = _users.Where(u => !u.IsActive || u.IsDeleted).ToList();
            }

            dgvUsers.Rows.Clear();
            foreach (var u in _users)
            {
                string lastLogin = u.LastLoginUtc.HasValue
                    ? u.LastLoginUtc.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                    : "Never";
                string statusText = (u.IsDeleted || !u.IsActive) ? "Inactive" : "Active";

                int rowIndex = dgvUsers.Rows.Add(
                    u.FullName,
                    u.Username,
                    u.RoleName,
                    u.Email ?? string.Empty,
                    statusText,
                    lastLogin);

                dgvUsers.Rows[rowIndex].Tag = u;
                if (u.IsDeleted)
                {
                    dgvUsers.Rows[rowIndex].DefaultCellStyle.ForeColor = Theme.TextMuted;
                }
            }

            paginationBar.SetPagination(result.Page, result.PageSize, result.TotalCount);
            emptyStateUsers.Visible = _users.Count == 0;
            dgvUsers.Visible = _users.Count > 0;
            UpdateSelectedUserButtons();
        }

        private async Task LoadRolesAndPermissionsAsync()
        {
            _roles = await _usersService.GetRolesAsync();
            _permissions = await _usersService.GetPermissionsAsync();

            _loadingPermissions = true;
            lstRoles.DataSource = null;
            lstRoles.DataSource = _roles;
            lstRoles.DisplayMember = "Name";
            lstRoles.ValueMember = "Id";
            _loadingPermissions = false;

            if (_roles.Count > 0)
            {
                lstRoles.SelectedIndex = 0;
                BindRolePermissions(_roles[0]);
            }
        }

        private void BindRolePermissions(RoleDto role)
        {
            _loadingPermissions = true;
            clbPermissions.Items.Clear();

            var assigned = new HashSet<string>(
                role.PermissionCodes ?? new List<string>(),
                StringComparer.OrdinalIgnoreCase);

            foreach (var perm in _permissions)
            {
                string label = string.Format("[{0}] {1} ({2})", perm.Module, perm.Name, perm.Code);
                int idx = clbPermissions.Items.Add(new PermissionItem(perm.Code, label));
                if (assigned.Contains(perm.Code))
                {
                    clbPermissions.SetItemChecked(idx, true);
                }
            }

            lblRoleTitle.Text = role.Name + " Permissions";
            lblRoleDesc.Text = role.Description ?? string.Empty;
            _loadingPermissions = false;
        }

        private UserDto GetSelectedUser()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                return null;
            }
            return dgvUsers.SelectedRows[0].Tag as UserDto;
        }

        private void UpdateSelectedUserButtons()
        {
            var selected = GetSelectedUser();
            bool hasSelection = selected != null;
            bool isArchived = hasSelection && selected.IsDeleted;
            btnEditUser.Enabled = hasSelection && !isArchived;
            btnToggleActive.Enabled = hasSelection && !isArchived;
            btnArchiveUser.Enabled = hasSelection && !isArchived;
            btnRestoreUser.Enabled = isArchived;
            btnResetPassword.Enabled = hasSelection && !isArchived;
            if (hasSelection && !isArchived)
            {
                btnToggleActive.Text = selected.IsActive ? "Deactivate" : "Activate";
                btnToggleActive.Variant = selected.IsActive ? RmsButtonVariant.Danger : RmsButtonVariant.Secondary;
            }
        }

        private async void searchUsers_SearchChanged(object sender, string text)
        {
            _search = text;
            _currentPage = 1;
            try
            {
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
        }

        private async void cmbUserStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_usersService == null) return;
            _currentPage = 1;
            try { await LoadUsersPageAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void chkShowArchivedUsers_CheckedChanged(object sender, EventArgs e)
        {
            if (_usersService == null) return;
            _currentPage = 1;
            try { await LoadUsersPageAsync(); }
            catch (ApiException ex) { Notify(ex.Message, ToastTone.Error); }
        }

        private async void btnRestoreUser_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            if (selected == null || !selected.IsDeleted) return;

            loadingOverlay.ShowLoading("Restoring employee...");
            try
            {
                await _usersService.RestoreUserAsync(selected.Id);
                Notify("Employee restored.", ToastTone.Success);
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void paginationBar_PageChanged(object sender, PageChangedEventArgs e)
        {
            _currentPage = e.Page;
            _pageSize = e.PageSize;
            try
            {
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedUserButtons();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var u = GetSelectedUser();
            if (u == null) return;

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Employee ID", u.Id.ToString()),
                new KeyValuePair<string, string>("Full Name", u.FullName),
                new KeyValuePair<string, string>("Username", u.Username),
                new KeyValuePair<string, string>("Role", u.RoleName),
                new KeyValuePair<string, string>("Email", u.Email ?? "-"),
                new KeyValuePair<string, string>("Phone", u.Phone ?? "-"),
                new KeyValuePair<string, string>("Status", u.IsDeleted ? "Archived" : (u.IsActive ? "Active" : "Inactive")),
                new KeyValuePair<string, string>("Must Change Password", u.MustChangePassword ? "Yes" : "No"),
                new KeyValuePair<string, string>("Last Login", u.LastLoginUtc.HasValue ? u.LastLoginUtc.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : "Never")
            };

            using (var dlg = new RecordDetailDialog())
            {
                dlg.Initialize(u.FullName, "Employee Account Details", fields);
                dlg.ShowDialog(this);
            }
        }

        private async void btnArchiveUser_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            if (selected == null)
            {
                return;
            }

            if (!UiHelpers.ConfirmDestructiveAction(this, "deactivate", selected.FullName))
            {
                return;
            }

            loadingOverlay.ShowLoading("Deactivating employee...");
            try
            {
                await _usersService.ArchiveUserAsync(selected.Id);
                Notify("Employee deactivated.", ToastTone.Success);
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var dialog = new UserEditorDialog())
            {
                dialog.Initialize(_usersService, _roles);
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Employee added successfully.", ToastTone.Success);
                    await LoadUsersPageAsync();
                }
            }
        }

        private async void btnEditUser_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            if (selected == null)
            {
                return;
            }

            using (var dialog = new UserEditorDialog())
            {
                dialog.Initialize(_usersService, _roles, selected);
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Notify("Employee updated successfully.", ToastTone.Success);
                    await LoadUsersPageAsync();
                }
            }
        }

        private async void btnToggleActive_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            if (selected == null)
            {
                return;
            }

            string action = selected.IsActive ? "deactivate" : "activate";
            if (!UiHelpers.ConfirmDestructiveAction(this, action, selected.FullName))
            {
                return;
            }

            loadingOverlay.ShowLoading("Updating account status...");
            try
            {
                if (selected.IsActive)
                {
                    await _usersService.DeactivateUserAsync(selected.Id);
                    Notify("Employee deactivated and sessions revoked.", ToastTone.Success);
                }
                else
                {
                    await _usersService.ActivateUserAsync(selected.Id);
                    Notify("Employee activated.", ToastTone.Success);
                }
                await LoadUsersPageAsync();
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            if (selected == null)
            {
                return;
            }

            string newPassword = PromptForNewPassword(selected.FullName);
            if (string.IsNullOrEmpty(newPassword))
            {
                return;
            }

            loadingOverlay.ShowLoading("Resetting password...");
            try
            {
                await _usersService.ResetPasswordAsync(selected.Id, newPassword);
                Notify("Password reset. User will be prompted to change it.", ToastTone.Success);
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private string PromptForNewPassword(string employeeName)
        {
            using (var prompt = new InputPromptDialog())
            {
                prompt.ConfigureTextPrompt(
                    "Reset Password",
                    "Enter a new temporary password for " + employeeName + " (min. 8 characters):",
                    true,
                    "Reset");

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    if (prompt.TextValue.Length < 8)
                    {
                        Notify("Password must be at least 8 characters.", ToastTone.Warning);
                        return null;
                    }
                    return prompt.TextValue;
                }
                return null;
            }
        }

        private void lstRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingPermissions)
            {
                return;
            }

            var role = lstRoles.SelectedItem as RoleDto;
            if (role != null)
            {
                BindRolePermissions(role);
            }
        }

        private async void btnSavePermissions_Click(object sender, EventArgs e)
        {
            var role = lstRoles.SelectedItem as RoleDto;
            if (role == null || _usersService == null)
            {
                return;
            }

            var selectedCodes = new List<string>();
            foreach (var item in clbPermissions.CheckedItems)
            {
                var perm = item as PermissionItem;
                if (perm != null)
                {
                    selectedCodes.Add(perm.Code);
                }
            }

            btnSavePermissions.Enabled = false;
            loadingOverlay.ShowLoading("Saving role permissions...");
            try
            {
                var updated = await _usersService.UpdateRolePermissionsAsync(role.Id, selectedCodes);
                role.PermissionCodes = updated.PermissionCodes;
                Notify("Permissions updated for " + role.Name + ".", ToastTone.Success);
            }
            catch (ApiException ex)
            {
                Notify(ex.Message, ToastTone.Error);
            }
            finally
            {
                btnSavePermissions.Enabled = true;
                loadingOverlay.HideLoading();
            }
        }

        private void Notify(string message, ToastTone tone)
        {
            if (_showToast != null)
            {
                _showToast(message, tone);
            }
        }

        private sealed class PermissionItem
        {
            public string Code { get; private set; }
            public string Label { get; private set; }

            public PermissionItem(string code, string label)
            {
                Code = code;
                Label = label;
            }

            public override string ToString()
            {
                return Label;
            }
        }
    }
}
