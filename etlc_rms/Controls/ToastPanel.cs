using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public enum ToastTone
    {
        Info,
        Success,
        Warning,
        Error
    }

    public partial class ToastPanel : UserControl
    {
        private ToastTone _tone = ToastTone.Info;
        private int _autoHideMs = 4000;

        public ToastPanel()
        {
            InitializeComponent();
            ApplyTone();
        }

        [Category("ETLC RMS")]
        [Description("Semantic tone of the toast notification.")]
        [DefaultValue(ToastTone.Info)]
        public ToastTone Tone
        {
            get { return _tone; }
            set
            {
                _tone = value;
                ApplyTone();
            }
        }

        [Category("ETLC RMS")]
        [Description("Message text displayed in the toast.")]
        [DefaultValue("Notification message")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value ?? string.Empty; }
        }

        [Category("ETLC RMS")]
        [Description("Milliseconds before the toast hides automatically. Set to 0 to disable auto-hide.")]
        [DefaultValue(4000)]
        public int AutoHideMs
        {
            get { return _autoHideMs; }
            set { _autoHideMs = value < 0 ? 0 : value; }
        }

        public void ShowToast(string message, ToastTone tone = ToastTone.Success, int? durationMs = null)
        {
            Message = message;
            Tone = tone;
            Visible = true;
            BringToFront();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            autoHideTimer.Stop();
            int timeout = durationMs.HasValue ? durationMs.Value : _autoHideMs;
            if (timeout > 0)
            {
                autoHideTimer.Interval = timeout;
                autoHideTimer.Start();
            }
        }

        public void HideToast()
        {
            autoHideTimer.Stop();
            Visible = false;
        }

        private void ApplyTone()
        {
            Color accent;
            Color bg;
            string glyph;

            switch (_tone)
            {
                case ToastTone.Success:
                    accent = Theme.Success;
                    bg = Theme.SuccessTint;
                    glyph = "\uE73E";
                    break;
                case ToastTone.Warning:
                    accent = Theme.Warning;
                    bg = Theme.WarningTint;
                    glyph = "\uE7BA";
                    break;
                case ToastTone.Error:
                    accent = Theme.Danger;
                    bg = Theme.DangerTint;
                    glyph = "\uEA39";
                    break;
                case ToastTone.Info:
                default:
                    accent = Theme.Info;
                    bg = Theme.InfoTint;
                    glyph = "\uE946";
                    break;
            }

            pnlCard.CardColor = bg;
            pnlCard.BorderColor = accent;
            pnlAccent.BackColor = accent;
            lblIcon.Text = glyph;
            lblIcon.ForeColor = accent;
            lblIcon.BackColor = bg;
            lblMessage.ForeColor = Theme.Text;
            lblMessage.BackColor = bg;
            btnClose.BackColor = bg;
            btnClose.ForeColor = Theme.TextMuted;
        }

        private void autoHideTimer_Tick(object sender, EventArgs e)
        {
            HideToast();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            HideToast();
        }
    }
}
