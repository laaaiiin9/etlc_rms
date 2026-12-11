using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Inventory;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Inventory
{
    public partial class CategoryEditorDialog : Form
    {
        private InventoryApiService _inventoryService;
        private CategoryDto _editing;

        public CategoryEditorDialog()
        {
            InitializeComponent();
        }

        public void Initialize(InventoryApiService inventoryService, CategoryDto editing = null)
        {
            _inventoryService = inventoryService;
            _editing = editing;

            if (_editing != null)
            {
                Text = "Edit Category";
                lblTitle.Text = "Edit Category";
                txtCode.InputText = _editing.Code;
                txtName.InputText = _editing.Name;
                txtDescription.InputText = _editing.Description ?? string.Empty;
                chkActive.Checked = _editing.IsActive;
            }
            else
            {
                Text = "Add Category";
                lblTitle.Text = "Add Category";
                chkActive.Checked = true;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_inventoryService == null)
            {
                return;
            }

            lblError.Visible = false;
            txtCode.ClearError();
            txtName.ClearError();

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtCode.InputText))
            {
                txtCode.ErrorMessage = "Code is required.";
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtName.InputText))
            {
                txtName.ErrorMessage = "Name is required.";
                valid = false;
            }
            if (!valid)
            {
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving category...");
            try
            {
                var req = new SaveCategoryRequest
                {
                    Code = txtCode.InputText.Trim(),
                    Name = txtName.InputText.Trim(),
                    Description = txtDescription.InputText.Trim(),
                    IsActive = chkActive.Checked
                };

                if (_editing == null)
                {
                    await _inventoryService.CreateCategoryAsync(req);
                }
                else
                {
                    await _inventoryService.UpdateCategoryAsync(_editing.Id, req);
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
