using System.ComponentModel;
using System.Windows.Forms;

namespace etlc_rms.Controls
{
    public partial class LoadingOverlay : UserControl
    {
        public LoadingOverlay()
        {
            InitializeComponent();
        }

        [Category("ETLC RMS")]
        [Description("Message shown while an operation is in progress.")]
        [DefaultValue("Loading, please wait...")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = string.IsNullOrWhiteSpace(value) ? "Loading, please wait..." : value; }
        }

        public void ShowLoading(string message = "Loading, please wait...")
        {
            Message = message;
            Visible = true;
            BringToFront();
        }

        public void HideLoading()
        {
            Visible = false;
        }
    }
}
