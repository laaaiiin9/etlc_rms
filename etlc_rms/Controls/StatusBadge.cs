using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public enum StatusBadgeTone
    {
        Neutral,
        Success,
        Warning,
        Danger,
        Info
    }

    public class StatusBadge : Control
    {
        private StatusBadgeTone _tone = StatusBadgeTone.Neutral;

        public StatusBadge()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Font = new Font(Theme.FontFamilyName, Theme.CaptionSize, FontStyle.Bold);
            Size = new Size(96, 26);
            Text = "Status";
        }

        [Category("ETLC RMS")]
        [Description("Semantic tone controlling the badge background and text colors.")]
        [DefaultValue(StatusBadgeTone.Neutral)]
        public StatusBadgeTone Tone
        {
            get { return _tone; }
            set
            {
                if (_tone != value)
                {
                    _tone = value;
                    Invalidate();
                }
            }
        }

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                Invalidate();
            }
        }

        public void SetStatus(string text, StatusBadgeTone tone)
        {
            Text = text;
            Tone = tone;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBack = Parent != null ? Parent.BackColor : Theme.Surface;
            using (var clearBrush = new SolidBrush(parentBack))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color bg;
            Color fg;
            ResolveColors(out bg, out fg);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            int radius = Height / 2;
            using (var path = Theme.CreateRoundedRectPath(rect, radius))
            using (var fillBrush = new SolidBrush(bg))
            {
                g.FillPath(fillBrush, path);
            }

            int dotSize = 7;
            int dotX = 10;
            int dotY = (Height - dotSize) / 2;
            using (var dotBrush = new SolidBrush(fg))
            {
                g.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);
            }

            var textRect = new Rectangle(dotX + dotSize + 6, 0, Width - (dotX + dotSize + 14), Height);
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ResolveColors(out Color bg, out Color fg)
        {
            switch (_tone)
            {
                case StatusBadgeTone.Success:
                    bg = Theme.SuccessTint;
                    fg = Theme.Success;
                    break;
                case StatusBadgeTone.Warning:
                    bg = Theme.WarningTint;
                    fg = Theme.Warning;
                    break;
                case StatusBadgeTone.Danger:
                    bg = Theme.DangerTint;
                    fg = Theme.Danger;
                    break;
                case StatusBadgeTone.Info:
                    bg = Theme.InfoTint;
                    fg = Theme.Info;
                    break;
                case StatusBadgeTone.Neutral:
                default:
                    bg = Theme.NeutralTint;
                    fg = Theme.TextMuted;
                    break;
            }
        }
    }
}
