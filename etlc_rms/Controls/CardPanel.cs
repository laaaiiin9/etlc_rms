using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public class CardPanel : Panel
    {
        private int _cornerRadius = Theme.CornerRadius;
        private Color _cardColor = Theme.Surface;
        private Color _borderColor = Theme.Border;
        private int _borderThickness = 1;

        public CardPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            BackColor = Theme.Surface;
            Padding = new Padding(Theme.CardPadding);
        }

        [Category("ETLC RMS")]
        [Description("Corner radius in pixels.")]
        [DefaultValue(8)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set
            {
                int clamped = value < 0 ? 0 : value;
                if (_cornerRadius != clamped)
                {
                    _cornerRadius = clamped;
                    Invalidate();
                }
            }
        }

        [Category("ETLC RMS")]
        [Description("Fill color of the rounded card.")]
        public Color CardColor
        {
            get { return _cardColor; }
            set
            {
                if (_cardColor != value)
                {
                    _cardColor = value;
                    BackColor = value;
                    Invalidate();
                }
            }
        }

        [Category("ETLC RMS")]
        [Description("Border color of the rounded card.")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                if (_borderColor != value)
                {
                    _borderColor = value;
                    Invalidate();
                }
            }
        }

        [Category("ETLC RMS")]
        [Description("Border thickness in pixels.")]
        [DefaultValue(1)]
        public int BorderThickness
        {
            get { return _borderThickness; }
            set
            {
                int clamped = value < 0 ? 0 : value;
                if (_borderThickness != clamped)
                {
                    _borderThickness = clamped;
                    Invalidate();
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBack = Parent != null ? Parent.BackColor : Theme.Background;
            using (var clearBrush = new SolidBrush(parentBack))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            using (var path = Theme.CreateRoundedRectPath(rect, _cornerRadius))
            {
                using (var fillBrush = new SolidBrush(_cardColor))
                {
                    g.FillPath(fillBrush, path);
                }

                if (_borderThickness > 0)
                {
                    using (var pen = new Pen(_borderColor, _borderThickness))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }
    }
}
