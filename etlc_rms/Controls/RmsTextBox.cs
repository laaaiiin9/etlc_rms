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
        private bool _digitsOnly;
        private string _prefixText = string.Empty;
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

        [Category("ETLC RMS")]
        [Description("Non-editable prefix text shown inside the left edge of the input box (e.g. +63).")]
        [DefaultValue("")]
        public string PrefixText
        {
            get { return _prefixText; }
            set
            {
                _prefixText = value ?? string.Empty;
                lblPrefix.Text = _prefixText;
                lblPrefix.Visible = !string.IsNullOrEmpty(_prefixText);
            }
        }

        [Category("ETLC RMS")]
        [Description("When true, restricts typed input to numeric digits only.")]
        [DefaultValue(false)]
        public bool DigitsOnly
        {
            get { return _digitsOnly; }
            set { _digitsOnly = value; }
        }

        public void SetPhPhone(string rawPhone)
        {
            if (string.IsNullOrWhiteSpace(rawPhone))
            {
                InputText = string.Empty;
                return;
            }

            string digits = ExtractDigits(rawPhone);
            if (digits.StartsWith("63") && digits.Length > 10)
            {
                digits = digits.Substring(2);
            }
            else if (digits.StartsWith("0") && digits.Length >= 10)
            {
                digits = digits.Substring(1);
            }

            if (digits.Length > 10)
            {
                digits = digits.Substring(0, 10);
            }

            InputText = digits;
        }

        public bool TryGetPhPhone(out string formattedPhone, out string errorMessage)
        {
            string digits = ExtractDigits(InputText);
            if (string.IsNullOrEmpty(digits))
            {
                formattedPhone = string.Empty;
                errorMessage = null;
                return true;
            }

            if (digits.StartsWith("63") && digits.Length > 10)
            {
                digits = digits.Substring(2);
            }
            else if (digits.StartsWith("0") && digits.Length >= 10)
            {
                digits = digits.Substring(1);
            }

            if (digits.StartsWith("9"))
            {
                if (digits.Length != 10)
                {
                    formattedPhone = string.Empty;
                    errorMessage = "Enter 10 digits after +63 (e.g. 9171234567).";
                    return false;
                }
            }
            else if (digits.Length < 9 || digits.Length > 10)
            {
                formattedPhone = string.Empty;
                errorMessage = "Enter 9-10 digits after +63 (e.g. 9171234567).";
                return false;
            }

            formattedPhone = "+63" + digits;
            errorMessage = null;
            return true;
        }

        private static string ExtractDigits(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            var chars = new char[value.Length];
            int count = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsDigit(value[i]))
                {
                    chars[count++] = value[i];
                }
            }
            return new string(chars, 0, count);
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

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_digitsOnly && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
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
