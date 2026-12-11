using System.ComponentModel;
using System.Windows.Forms;

namespace etlc_rms.Controls
{
    public partial class PageHeader : UserControl
    {
        public PageHeader()
        {
            InitializeComponent();
        }

        [Category("ETLC RMS")]
        [Description("Main title of the page.")]
        [DefaultValue("Page Title")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Secondary subtitle or description displayed under the page title.")]
        [DefaultValue("Page subtitle")]
        public string Subtitle
        {
            get { return lblSubtitle.Text; }
            set
            {
                lblSubtitle.Text = value ?? string.Empty;
                lblSubtitle.Visible = !string.IsNullOrWhiteSpace(value);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FlowLayoutPanel ActionsPanel
        {
            get { return flpActions; }
        }
    }
}
