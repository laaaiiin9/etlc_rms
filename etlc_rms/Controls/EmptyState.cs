using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace etlc_rms.Controls
{
    [DefaultEvent("ActionClicked")]
    public partial class EmptyState : UserControl
    {
        public EmptyState()
        {
            InitializeComponent();
        }

        [Category("ETLC RMS")]
        [Description("Segoe MDL2 Assets glyph shown above the title.")]
        [DefaultValue("\uE7B8")]
        public string IconGlyph
        {
            get { return lblIcon.Text; }
            set { lblIcon.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Headline displayed in the empty state.")]
        [DefaultValue("No records found")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Helpful guidance text explaining what the user can do.")]
        [DefaultValue("Try adjusting your search filters or add a new item to get started.")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Text on the optional primary action button. Leave empty to hide the button.")]
        [DefaultValue("Add New")]
        public string ActionText
        {
            get { return btnAction.Text; }
            set
            {
                btnAction.Text = value ?? string.Empty;
                btnAction.Visible = !string.IsNullOrWhiteSpace(value);
            }
        }

        public event EventHandler ActionClicked;

        private void btnAction_Click(object sender, EventArgs e)
        {
            var handler = ActionClicked;
            if (handler != null)
            {
                handler(this, e);
            }
        }
    }
}
