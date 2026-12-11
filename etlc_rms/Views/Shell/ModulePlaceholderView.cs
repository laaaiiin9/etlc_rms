using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Views.Shell
{
    public partial class ModulePlaceholderView : UserControl, IModuleView
    {
        public ModulePlaceholderView()
        {
            InitializeComponent();
        }

        [Category("ETLC RMS")]
        [DefaultValue("Module")]
        public string PageTitle
        {
            get { return pageHeader.Title; }
            set
            {
                pageHeader.Title = value ?? "Module";
                emptyState.Title = value + " module";
            }
        }

        [Category("ETLC RMS")]
        [DefaultValue("Module overview")]
        public string Subtitle
        {
            get { return pageHeader.Subtitle; }
            set { pageHeader.Subtitle = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [DefaultValue("\uE7B8")]
        public string IconGlyph
        {
            get { return emptyState.IconGlyph; }
            set { emptyState.IconGlyph = value ?? "\uE7B8"; }
        }

        [Category("ETLC RMS")]
        [DefaultValue("This module is scheduled for an upcoming build phase.")]
        public string DescriptionText
        {
            get { return emptyState.Message; }
            set { emptyState.Message = value ?? string.Empty; }
        }

        public Task LoadDataAsync()
        {
            return Task.CompletedTask;
        }
    }
}
