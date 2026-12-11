using System;
using System.ComponentModel;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    [DefaultEvent("SearchChanged")]
    public partial class SearchBox : UserControl
    {
        private int _debounceMs = 300;
        private string _placeholderText = "Search...";
        private bool _showingPlaceholder;

        public SearchBox()
        {
            InitializeComponent();
            ApplyPlaceholder();
        }

        [Category("ETLC RMS")]
        [Description("Delay in milliseconds before SearchChanged fires after typing.")]
        [DefaultValue(300)]
        public int DebounceMs
        {
            get { return _debounceMs; }
            set
            {
                _debounceMs = value < 50 ? 50 : value;
                debounceTimer.Interval = _debounceMs;
            }
        }

        [Category("ETLC RMS")]
        [Description("Hint text shown when the search box is empty.")]
        [DefaultValue("Search...")]
        public string PlaceholderText
        {
            get { return _placeholderText; }
            set
            {
                _placeholderText = value ?? string.Empty;
                if (_showingPlaceholder)
                {
                    txtSearch.Text = _placeholderText;
                }
            }
        }

        [Browsable(false)]
        public string SearchText
        {
            get { return _showingPlaceholder ? string.Empty : txtSearch.Text.Trim(); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    ApplyPlaceholder();
                }
                else
                {
                    _showingPlaceholder = false;
                    txtSearch.ForeColor = Theme.Text;
                    txtSearch.Text = value;
                }
                btnClear.Visible = !string.IsNullOrEmpty(SearchText);
            }
        }

        public event EventHandler<string> SearchChanged;

        public void FocusSearch()
        {
            txtSearch.Focus();
            if (!_showingPlaceholder)
            {
                txtSearch.SelectAll();
            }
        }

        private void ApplyPlaceholder()
        {
            if (txtSearch.Focused)
            {
                _showingPlaceholder = false;
                txtSearch.Text = string.Empty;
                txtSearch.ForeColor = Theme.Text;
            }
            else
            {
                _showingPlaceholder = true;
                txtSearch.Text = _placeholderText;
                txtSearch.ForeColor = Theme.TextMuted;
            }
            btnClear.Visible = false;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            pnlBorder.BorderColor = Theme.Primary;
            if (_showingPlaceholder)
            {
                _showingPlaceholder = false;
                txtSearch.Text = string.Empty;
                txtSearch.ForeColor = Theme.Text;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            pnlBorder.BorderColor = Theme.Border;
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                ApplyPlaceholder();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _showingPlaceholder)
            {
                return;
            }

            btnClear.Visible = !string.IsNullOrEmpty(txtSearch.Text);
            debounceTimer.Stop();
            debounceTimer.Interval = _debounceMs;
            debounceTimer.Start();
        }

        private void debounceTimer_Tick(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            RaiseSearchChanged();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            _showingPlaceholder = false;
            txtSearch.Text = string.Empty;
            txtSearch.ForeColor = Theme.Text;
            btnClear.Visible = false;
            txtSearch.Focus();
            RaiseSearchChanged();
        }

        private void RaiseSearchChanged()
        {
            var handler = SearchChanged;
            if (handler != null)
            {
                handler(this, SearchText);
            }
        }
    }
}
