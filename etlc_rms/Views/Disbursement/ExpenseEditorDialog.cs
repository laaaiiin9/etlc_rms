using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.contracts.Disbursement;
using etlc_rms.Services;
using etlc_rms.Services.Http;

namespace etlc_rms.Views.Disbursement
{
    public partial class ExpenseEditorDialog : Form
    {
        private DisbursementApiService _service;
        private string _selectedFilePath;

        public ExpenseEditorDialog()
        {
            InitializeComponent();
            cmbMethod.SelectedIndex = 0;
        }

        public void Initialize(DisbursementApiService service, List<ExpenseCategoryDto> categories)
        {
            _service = service;
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            dtpDate.Value = DateTime.Today;
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Receipt or Supporting Document";
                ofd.Filter = "Documents & Images|*.pdf;*.png;*.jpg;*.jpeg;*.webp|All Files|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    _selectedFilePath = ofd.FileName;
                    lblAttachment.Text = Path.GetFileName(_selectedFilePath);
                }
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            if (_service == null) return;
            lblError.Visible = false;
            txtDescription.ClearError();

            if (cmbCategory.SelectedValue == null)
            {
                lblError.Text = "Please select an expense category.";
                lblError.Visible = true;
                return;
            }
            if (numAmount.Value <= 0)
            {
                lblError.Text = "Amount must be greater than zero.";
                lblError.Visible = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDescription.InputText))
            {
                txtDescription.ErrorMessage = "Description is required.";
                return;
            }

            btnSave.Enabled = false;
            loadingOverlay.ShowLoading("Saving expense...");
            try
            {
                int? attachmentId = null;
                if (!string.IsNullOrEmpty(_selectedFilePath))
                {
                    var uploaded = await _service.UploadAttachmentAsync(_selectedFilePath, "Expense", 0);
                    if (uploaded != null) attachmentId = uploaded.Id;
                }

                await _service.CreateExpenseAsync(new CreateExpenseRequest
                {
                    ExpenseCategoryId = (int)cmbCategory.SelectedValue,
                    ExpenseDateUtc = dtpDate.Value.ToUniversalTime(),
                    Amount = numAmount.Value,
                    PaymentMethod = cmbMethod.SelectedItem != null ? cmbMethod.SelectedItem.ToString() : "Cash",
                    Payee = txtPayee.InputText.Trim(),
                    ReferenceNumber = txtReference.InputText.Trim(),
                    Description = txtDescription.InputText.Trim(),
                    AttachmentId = attachmentId
                });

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
