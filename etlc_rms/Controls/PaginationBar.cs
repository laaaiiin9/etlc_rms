using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace etlc_rms.Controls
{
    public class PageChangedEventArgs : EventArgs
    {
        public int Page { get; private set; }
        public int PageSize { get; private set; }

        public PageChangedEventArgs(int page, int pageSize)
        {
            Page = page;
            PageSize = pageSize;
        }
    }

    [DefaultEvent("PageChanged")]
    public partial class PaginationBar : UserControl
    {
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int _totalCount;
        private int _pageSize = 25;
        private bool _updatingUi;

        public PaginationBar()
        {
            InitializeComponent();
            _updatingUi = true;
            cmbPageSize.SelectedIndex = 1; // 25
            _updatingUi = false;
            UpdateState();
        }

        [Category("ETLC RMS")]
        [Description("Current 1-based page number.")]
        [DefaultValue(1)]
        public int CurrentPage
        {
            get { return _currentPage; }
            set
            {
                _currentPage = value < 1 ? 1 : value;
                UpdateState();
            }
        }

        [Category("ETLC RMS")]
        [Description("Number of items per page.")]
        [DefaultValue(25)]
        public int PageSize
        {
            get { return _pageSize; }
            set
            {
                _pageSize = value <= 0 ? 25 : value;
                SelectPageSizeInCombo(_pageSize);
                UpdateState();
            }
        }

        public event EventHandler<PageChangedEventArgs> PageChanged;

        public void SetPagination(int currentPage, int pageSize, int totalCount)
        {
            _currentPage = currentPage < 1 ? 1 : currentPage;
            _pageSize = pageSize <= 0 ? 25 : pageSize;
            _totalCount = totalCount < 0 ? 0 : totalCount;
            _totalPages = _totalCount == 0 ? 1 : (int)Math.Ceiling((double)_totalCount / _pageSize);
            if (_currentPage > _totalPages)
            {
                _currentPage = _totalPages;
            }

            SelectPageSizeInCombo(_pageSize);
            UpdateState();
        }

        private void SelectPageSizeInCombo(int pageSize)
        {
            _updatingUi = true;
            string target = pageSize.ToString();
            for (int i = 0; i < cmbPageSize.Items.Count; i++)
            {
                if (string.Equals(cmbPageSize.Items[i].ToString(), target, StringComparison.Ordinal))
                {
                    cmbPageSize.SelectedIndex = i;
                    break;
                }
            }
            _updatingUi = false;
        }

        private void UpdateState()
        {
            int startItem = _totalCount == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int endItem = Math.Min(_currentPage * _pageSize, _totalCount);

            lblSummary.Text = _totalCount == 0
                ? "Showing 0 results"
                : string.Format("Showing {0}-{1} of {2}", startItem, endItem, _totalCount);

            lblPageInfo.Text = string.Format("Page {0} of {1}", _currentPage, _totalPages);
            btnPrevious.Enabled = _currentPage > 1;
            btnNext.Enabled = _currentPage < _totalPages;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_currentPage <= 1)
            {
                return;
            }
            _currentPage--;
            UpdateState();
            RaisePageChanged();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentPage >= _totalPages)
            {
                return;
            }
            _currentPage++;
            UpdateState();
            RaisePageChanged();
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingUi || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            int parsed;
            if (cmbPageSize.SelectedItem != null && int.TryParse(cmbPageSize.SelectedItem.ToString(), out parsed))
            {
                _pageSize = parsed;
                _currentPage = 1;
                UpdateState();
                RaisePageChanged();
            }
        }

        private void RaisePageChanged()
        {
            var handler = PageChanged;
            if (handler != null)
            {
                handler(this, new PageChangedEventArgs(_currentPage, _pageSize));
            }
        }
    }
}
