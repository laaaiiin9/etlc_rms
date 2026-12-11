using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    [DefaultEvent("TextChanged")]
    public partial class RmsTextBox : UserControl
    {
        private bool _isFocused;
        private bool _isPassword;
        private bool _passwordVisible;
        private string _errorMessage = string.Empty;

        public RmsTextBox()
        {
            InitializeComponent();
            UpdateBorderColor();
            UpdatePasswordState();
        }

        [Category("ETLC RMS")]
        [Description("Field label displayed above the input box.")]
        [DefaultValue("Label")]
        public string LabelText
        {
            get { return lblCaption.Text; }
            set { lblCaption.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Text value inside the input box.")]
        [DefaultValue("")]
        public string InputText
        {
            get { return txtInput.Text; }
            set { txtInput.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Enables password masking and shows a visibility toggle button.")]
        [DefaultValue(false)]
        public bool IsPassword
        {
            get { return _isPassword; }
            set
            {
                _isPassword = value;
                _passwordVisible = false;
                UpdatePasswordState();
            }
        }

        [Category("ETLC RMS")]
        [Description("Inline validation error message displayed below the input box.")]
        [DefaultValue("")]
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value ?? string.Empty;
                lblError.Text = _errorMessage;
                lblError.Visible = !string.IsNullOrWhiteSpace(_errorMessage);
                UpdateBorderColor();
            }
        }

        [Category("ETLC RMS")]
        [Description("Maximum number of characters allowed in the input box.")]
        [DefaultValue(32767)]
        public int MaxLength
        {
            get { return txtInput.MaxLength; }
            set { txtInput.MaxLength = value; }
        }

        [Category("ETLC RMS")]
        [Description("Indicates whether the input box is read-only.")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get { return txtInput.ReadOnly; }
            set { txtInput.ReadOnly = value; }
        }

        [Browsable(false)]
        public TextBox InnerTextBox
        {
            get { return txtInput; }
        }

        public new event EventHandler TextChanged;

        public void FocusInput()
        {
            txtInput.Focus();
            txtInput.SelectAll();
        }

        public void ClearError()
        {
            ErrorMessage = string.Empty;
        }

        private void UpdatePasswordState()
        {
            btnTogglePassword.Visible = _isPassword;
            txtInput.UseSystemPasswordChar = _isPassword && !_passwordVisible;
            btnTogglePassword.Text = _passwordVisible ? "\uED1A" : "\uE7B3";
        }

        private void UpdateBorderColor()
        {
            if (!string.IsNullOrWhiteSpace(_errorMessage))
            {
                pnlBorder.BorderColor = Theme.Danger;
            }
            else if (_isFocused)
            {
                pnlBorder.BorderColor = Theme.Primary;
            }
            else
            {
                pnlBorder.BorderColor = Theme.Border;
            }
        }

        private void txtInput_Enter(object sender, EventArgs e)
        {
            _isFocused = true;
            UpdateBorderColor();
        }

        private void txtInput_Leave(object sender, EventArgs e)
        {
            _isFocused = false;
            UpdateBorderColor();
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_errorMessage))
            {
                ClearError();
            }

            var handler = TextChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            UpdatePasswordState();
            txtInput.Focus();
        }
    }
}
