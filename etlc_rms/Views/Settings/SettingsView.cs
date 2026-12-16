using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Settings;
using etlc_rms.Controls;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Settings
{
    public partial class SettingsView : UserControl, IModuleView
    {
        private SettingsApiService _settingsService;
        private Session _session;
        private Action<string, ToastTone> _showToast;

        public SettingsView()
        {
            InitializeComponent();
        }

        public string PageTitle
        {
            get { return "Settings"; }
        }

        public void Initialize(SettingsApiService settingsService, Session session, Action<string, ToastTone> showToast)
        {
            _settingsService = settingsService;
            _session = session;
            _showToast = showToast;
            bool canManage = _session != null && _session.HasPermission(Permissions.Settings.Manage);
            btnSave.Visible = canManage;
        }

        public async Task LoadDataAsync()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _settingsService == null) return;

            loadingOverlay.ShowLoading("Loading store settings...");
            try
            {
                var s = await _settingsService.GetStoreSettingAsync();
                txtStoreName.InputText = s.StoreName ?? string.Empty;
                txtBranchName.InputText = s.BranchName ?? string.Empty;
                txtAddress.InputText = s.Address ?? string.Empty;
                txtPhone.SetPhPhone(s.Phone);
                txtEmail.InputText = s.Email ?? string.Empty;
                txtTaxId.InputText = s.TaxId ?? string.Empty;
                numTaxRate.Value = Clamp(s.TaxRatePercent, numTaxRate.Minimum, numTaxRate.Maximum);
                chkTaxInclusive.Checked = s.IsTaxInclusive;
                numLoyaltyEarn.Value = Clamp(s.LoyaltyEarnAmountPerPoint, numLoyaltyEarn.Minimum, numLoyaltyEarn.Maximum);
                numLoyaltyValue.Value = Clamp(s.LoyaltyPointValue, numLoyaltyValue.Minimum, numLoyaltyValue.Maximum);
                numAdjThreshold.Value = Clamp(s.StockAdjustmentApprovalThreshold, numAdjThreshold.Minimum, numAdjThreshold.Maximum);
                txtReceiptFooter.InputText = s.ReceiptFooterText ?? string.Empty;
            }
            catch (ApiException ex)
            {
                if (_showToast != null) _showToast(ex.Message, ToastTone.Error);
            }
            finally
            {
                loadingOverlay.HideLoading();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_settingsService == null) return;
            txtStoreName.ClearError();
            txtPhone.ClearError();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtStoreName.InputText))
            {
                txtStoreName.ErrorMessage = "Store name is required.";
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
            loadingOverlay.ShowLoading("Saving settings...");
            try
            {
                await _settingsService.UpdateStoreSettingAsync(new UpdateStoreSettingRequest
                {
                    StoreName = txtStoreName.InputText.Trim(),
                    BranchName = txtBranchName.InputText.Trim(),
                    Address = txtAddress.InputText.Trim(),
                    Phone = formattedPhone,
                    Email = txtEmail.InputText.Trim(),
                    TaxId = txtTaxId.InputText.Trim(),
                    TaxRatePercent = numTaxRate.Value,
                    IsTaxInclusive = chkTaxInclusive.Checked,
                    LoyaltyEarnAmountPerPoint = numLoyaltyEarn.Value,
                    LoyaltyPointValue = numLoyaltyValue.Value,
                    StockAdjustmentApprovalThreshold = numAdjThreshold.Value,
                    ReceiptFooterText = txtReceiptFooter.InputText.Trim()
                });
                if (_showToast != null) _showToast("Store settings saved.", ToastTone.Success);
            }
            catch (ApiException ex)
            {
                if (_showToast != null) _showToast(ex.Message, ToastTone.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                loadingOverlay.HideLoading();
            }
        }

        private static decimal Clamp(decimal v, decimal min, decimal max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }
}
