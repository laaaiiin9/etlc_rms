using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using etlc_rms.Common;

namespace etlc_rms.Controls
{
    public enum RmsButtonVariant
    {
        Primary,
        Secondary,
        Danger,
        Ghost
    }

    [DefaultEvent("Click")]
    public class RmsButton : Button
    {
        private RmsButtonVariant _variant = RmsButtonVariant.Primary;
        private int _cornerRadius = Theme.CornerRadius;
        private bool _isHovered;
        private bool _isPressed;

        public RmsButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font(Theme.FontFamilyName, Theme.BodySize, FontStyle.Bold);
            Size = new Size(128, 40);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        [Category("ETLC RMS")]
        [Description("Visual style variant of the button.")]
        [DefaultValue(RmsButtonVariant.Primary)]
        public RmsButtonVariant Variant
        {
            get { return _variant; }
            set
            {
                if (_variant != value)
                {
                    _variant = value;
                    Invalidate();
                }
            }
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

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBack = Parent != null ? Parent.BackColor : Theme.Background;
            using (var clearBrush = new SolidBrush(parentBack))
            {
                g.FillRectangle(clearBrush, ClientRectangle);
            }

            Color fillColor;
            Color borderColor;
            Color textColor;
            ResolveColors(out fillColor, out borderColor, out textColor);

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            using (var path = Theme.CreateRoundedRectPath(rect, _cornerRadius))
            {
                using (var fillBrush = new SolidBrush(fillColor))
                {
                    g.FillPath(fillBrush, path);
                }

                if (borderColor != Color.Transparent)
                {
                    using (var borderPen = new Pen(borderColor, 1F))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }

                if (Focused && ShowFocusCues)
                {
                    var focusRect = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
                    using (var focusPath = Theme.CreateRoundedRectPath(focusRect, Math.Max(0, _cornerRadius - 2)))
                    using (var focusPen = new Pen(textColor, 1F))
                    {
                        focusPen.DashStyle = DashStyle.Dot;
                        g.DrawPath(focusPen, focusPath);
                    }
                }
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ResolveColors(out Color fillColor, out Color borderColor, out Color textColor)
        {
            if (!Enabled)
            {
                fillColor = Theme.NeutralTint;
                borderColor = Theme.Border;
                textColor = Theme.TextMuted;
                return;
            }

            switch (_variant)
            {
                case RmsButtonVariant.Secondary:
                    fillColor = _isPressed ? Theme.PrimaryTint : (_isHovered ? Theme.Background : Theme.Surface);
                    borderColor = _isHovered || _isPressed ? Theme.Primary : Theme.Border;
                    textColor = Theme.Text;
                    break;

                case RmsButtonVariant.Danger:
                    fillColor = _isPressed ? Theme.DangerDark : (_isHovered ? Theme.DangerHover : Theme.Danger);
                    borderColor = Color.Transparent;
                    textColor = Color.White;
                    break;

                case RmsButtonVariant.Ghost:
                    fillColor = _isPressed ? Theme.PrimaryTint : (_isHovered ? Theme.PrimaryTint : Color.Transparent);
                    borderColor = Color.Transparent;
                    textColor = Theme.Primary;
                    break;

                case RmsButtonVariant.Primary:
                default:
                    fillColor = _isPressed ? Theme.PrimaryDark : (_isHovered ? Theme.PrimaryHover : Theme.Primary);
                    borderColor = Color.Transparent;
                    textColor = Color.White;
                    break;
            }
        }
    }
}
