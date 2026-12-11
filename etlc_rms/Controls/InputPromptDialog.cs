using System;
using System.Windows.Forms;

namespace etlc_rms.Controls
{
    public partial class InputPromptDialog : Form
    {
        public InputPromptDialog()
        {
            InitializeComponent();
        }

        public string TextValue
        {
            get { return txtValue.Text; }
        }

        public decimal NumericValue
        {
            get { return numValue.Value; }
        }

        public string SecondaryTextValue
        {
            get { return txtSecondary.Text; }
        }

        public void ConfigureTextPrompt(string title, string prompt, bool isPassword = false, string okText = "Confirm")
        {
            Text = title;
            lblPrompt.Text = prompt;
            txtValue.Visible = true;
            txtValue.UseSystemPasswordChar = isPassword;
            txtValue.Text = string.Empty;
            numValue.Visible = false;
            txtSecondary.Visible = false;
            btnOk.Text = okText;
        }

        public void ConfigureNumberPrompt(
            string title,
            string prompt,
            decimal min = 0m,
            decimal max = 99999999m,
            bool showReasonBox = false,
            string defaultReason = "",
            string okText = "Confirm")
        {
            Text = title;
            lblPrompt.Text = prompt;
            txtValue.Visible = false;
            numValue.Visible = true;
            numValue.Minimum = min;
            numValue.Maximum = max;
            numValue.Value = 0m < min ? min : 0m;
            txtSecondary.Visible = showReasonBox;
            txtSecondary.Text = defaultReason ?? string.Empty;
            btnOk.Text = okText;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
