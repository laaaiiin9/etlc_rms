using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public enum KpiTrendTone
    {
        Neutral,
        Positive,
        Negative,
        Warning
    }

    public partial class KpiCard : UserControl
    {
        private KpiTrendTone _trendTone = KpiTrendTone.Neutral;

        public KpiCard()
        {
            InitializeComponent();
            ApplyTrendColor();
        }

        [Category("ETLC RMS")]
        [Description("Title of the KPI metric.")]
        [DefaultValue("Total Sales")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Primary formatted KPI value.")]
        [DefaultValue("₱0.00")]
        public string ValueText
        {
            get { return lblValue.Text; }
            set { lblValue.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Comparison or subtitle text below the value.")]
        [DefaultValue("vs previous period")]
        public string ChangeText
        {
            get { return lblChange.Text; }
            set { lblChange.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Segoe MDL2 Assets icon glyph displayed in the top-right badge.")]
        [DefaultValue("\uE7BF")]
        public string IconGlyph
        {
            get { return lblIcon.Text; }
            set { lblIcon.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Semantic color tone for the change indicator.")]
        [DefaultValue(KpiTrendTone.Neutral)]
        public KpiTrendTone TrendTone
        {
            get { return _trendTone; }
            set
            {
                _trendTone = value;
                ApplyTrendColor();
            }
        }

        private void ApplyTrendColor()
        {
            switch (_trendTone)
            {
                case KpiTrendTone.Positive:
                    lblChange.ForeColor = Theme.Success;
                    break;
                case KpiTrendTone.Negative:
                    lblChange.ForeColor = Theme.Danger;
                    break;
                case KpiTrendTone.Warning:
                    lblChange.ForeColor = Theme.Warning;
                    break;
                case KpiTrendTone.Neutral:
                default:
                    lblChange.ForeColor = Theme.TextMuted;
                    break;
            }
        }
    }
}
